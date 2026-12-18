using IAM.STS.Identity.Configuration;
using IAM.STS.Identity.Models;
using IdentityServer4.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IAM.STS.Identity.Filters;

/// <summary>
/// Chỉ cho phép gọi bằng service token do chính IdentityServer này cấp theo client_credentials:
/// token hợp lệ (chữ ký, hạn dùng), có scope được yêu cầu (xem <see cref="ServiceScopes"/>),
/// đúng audience, client_id nằm trong allow-list của scope đó (<see cref="ServiceApiConfiguration.Scopes"/>)
/// và KHÔNG phải token của người dùng (không có "sub").
/// 401 = không xác thực được, 403 = xác thực được nhưng không đủ quyền.
/// </summary>
public class ServiceTokenAuthorizeAttribute : TypeFilterAttribute
{
    public ServiceTokenAuthorizeAttribute(string scope) : base(typeof(ServiceTokenAuthorizeFilter))
    {
        Arguments = new object[] { scope };
    }
}

public class ServiceTokenAuthorizeFilter : IAsyncAuthorizationFilter
{
    private const string BearerPrefix = "Bearer ";

    private readonly string _scope;
    private readonly ITokenValidator _tokenValidator;
    private readonly ServiceApiConfiguration _config;
    private readonly ILogger<ServiceTokenAuthorizeFilter> _logger;

    public ServiceTokenAuthorizeFilter(
        string scope,
        ITokenValidator tokenValidator,
        IOptions<ServiceApiConfiguration> options,
        ILogger<ServiceTokenAuthorizeFilter> logger)
    {
        _scope = scope;
        _tokenValidator = tokenValidator;
        _config = options.Value;
        _logger = logger;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var header = context.HttpContext.Request.Headers["Authorization"].ToString();
        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            context.Result = Fail(401, ChangePasswordErrorCodes.InvalidServiceToken);
            return;
        }

        var token = header.Substring(BearerPrefix.Length).Trim();
        var result = await _tokenValidator.ValidateAccessTokenAsync(token, _scope);
        if (result.IsError)
        {
            // Thiếu scope là lỗi quyền (403); còn lại (hết hạn, sai chữ ký, ...) là lỗi xác thực (401)
            var insufficientScope = result.Error == "insufficient_scope";
            _logger.LogWarning("Service token rejected: {Error}", result.Error);
            context.Result = insufficientScope
                ? Fail(403, ChangePasswordErrorCodes.ForbiddenScope)
                : Fail(401, ChangePasswordErrorCodes.InvalidServiceToken);
            return;
        }

        var claims = result.Claims?.ToList() ?? new();
        var clientId = claims.FirstOrDefault(c => c.Type == "client_id")?.Value;
        var allowed = _config.Scopes != null && _config.Scopes.TryGetValue(_scope, out var clients) && clients != null
            ? clients
            : new();

        // Token của người dùng (có "sub") không được dùng thay cho service token
        if (claims.Any(c => c.Type == "sub")
            || string.IsNullOrEmpty(clientId)
            || !allowed.Contains(clientId, StringComparer.Ordinal))
        {
            _logger.LogWarning("Service token from client {ClientId} is not allowed", clientId);
            context.Result = Fail(403, ChangePasswordErrorCodes.ForbiddenClient);
            return;
        }

        if (!string.IsNullOrEmpty(_config.Audience)
            && !claims.Any(c => c.Type == "aud" && c.Value == _config.Audience))
        {
            context.Result = Fail(403, ChangePasswordErrorCodes.ForbiddenScope);
        }
    }

    private static ObjectResult Fail(int statusCode, string errorCode) =>
        new(new ChangePasswordResponse { Status = false, ErrorCode = errorCode }) { StatusCode = statusCode };
}
