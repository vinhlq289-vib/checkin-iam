using IAM.Admin.EntityFramework.Shared.Entities.Identity;
using IAM.STS.Identity.Configuration;
using IAM.STS.Identity.Configuration.Interfaces;
using IAM.STS.Identity.Filters;
using IAM.STS.Identity.Helpers;
using IAM.STS.Identity.Models;
using IAM.STS.Identity.Services;
using IdentityModel;
using IdentityServer4.Services;
using IdentityServer4.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace IAM.STS.Identity.Controllers.Internals;

[Route("api/users")]
[ApiController]
public class UserController<TUser, TKey> : ControllerBase
        where TUser : IdentityUser<TKey>, new()
        where TKey : IEquatable<TKey>
{
    private readonly HttpClient _httpClient;
    private readonly ITokenProvider _tokenProvider;
    private readonly IdentityHost _identityHost;
    private readonly UserManager<UserIdentity> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly SignInManager<UserIdentity> _signInManager;
    private readonly ITokenValidator _tokenValidator;
    private readonly IPersistedGrantService _persistedGrantService;
    private readonly ILogger<UserController<TUser, TKey>> _logger;
    private readonly string _adminRole;

    public UserController(
        HttpClient httpClient,
        ITokenProvider tokenProvider,
        IOptions<IdentityHost> options,
        UserManager<UserIdentity> userManager,
        IEmailSender emailSender,
        IHttpContextAccessor contextAccessor,
        SignInManager<UserIdentity> signInManager,
        ITokenValidator tokenValidator,
        IPersistedGrantService persistedGrantService,
        IRootConfiguration rootConfiguration,
        ILogger<UserController<TUser, TKey>> logger)
    {
        _adminRole = rootConfiguration.AdminConfiguration.AdministrationRole;
        _httpClient = httpClient;
        _identityHost = options.Value;
        _tokenProvider = tokenProvider;
        _userManager = userManager;
        _emailSender = emailSender;
        _contextAccessor = contextAccessor;
        _signInManager = signInManager;
        _tokenValidator = tokenValidator;
        _persistedGrantService = persistedGrantService;
        _logger = logger;
    }

    [HttpPost("create-account")]
    [ServiceTokenAuthorize(ServiceScopes.UsersCreate)]
    public async Task<IActionResult> InviteUser([FromBody] CreateAccountRequest model)
    {
        var userName = string.IsNullOrWhiteSpace(model.UserName) ? model.Email : model.UserName.Trim();
        if (string.IsNullOrWhiteSpace(userName))
        {
            return BadRequest("USERNAME_REQUIRED");
        }

        var email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        if (await _userManager.FindByNameAsync(userName) != null
            || (email != null && await _userManager.FindByEmailAsync(email) != null))
        {
            return BadRequest("USER_EXIST");
        }

        var user = new UserIdentity
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var response = new CreateAccountResponse
        {
            AccountId = user.Id.ToString(),
            Email = user.Email
        };

        return Ok(response);
    }

    [HttpGet("get-account")]
    [ServiceTokenAuthorize(ServiceScopes.UsersRead)]
    public async Task<IActionResult> GetUser([FromQuery] string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return BadRequest("NOT_FOUND_USER");
        }
        var response = new GetAccountResponse
        {
            AccountId = user.Id.ToString(),
            Email = user.Email
        };

        return Ok(response);
    }

    /// <summary>
    /// Quản trị viên của ứng dụng đặt lại mật khẩu cho tài khoản khác, gọi từ backend bằng service token. Không áp dụng
    /// cho tài khoản quản trị IAM (role Admin): backend của một ứng dụng không được chiếm quyền quản trị IAM.
    /// </summary>
    [HttpPost("set-password")]
    [ServiceTokenAuthorize(ServiceScopes.SetPassword)]
    public async Task<IActionResult> SetPassword([FromBody] SetAccountPasswordRequest model)
    {
        if (string.IsNullOrWhiteSpace(model?.UserId) || string.IsNullOrEmpty(model.NewPassword))
        {
            return ChangePasswordFail(400, ChangePasswordErrorCodes.InvalidRequest);
        }

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null)
        {
            return ChangePasswordFail(404, ChangePasswordErrorCodes.UserNotFound);
        }

        if (await _userManager.IsInRoleAsync(user, _adminRole))
        {
            return ChangePasswordFail(403, ChangePasswordErrorCodes.ProtectedAccount);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
        if (!result.Succeeded)
        {
            return ChangePasswordFail(
                400,
                ChangePasswordErrorCodes.PasswordPolicyFailed,
                result.Errors.Select(e => e.Code).ToList());
        }

        await _userManager.SetLockoutEndDateAsync(user, null);
        await _persistedGrantService.RemoveAllGrantsAsync(user.Id.ToString(), null, null);

        _logger.LogInformation("Password set by service for user {UserId}", user.Id);
        return Ok(new ChangePasswordResponse { Status = true });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            return BadRequest("NOT_FOUND_USER");
        }

        var result = await _userManager.ResetPasswordAsync(user, token, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        user.EmailConfirmed = true;

        await _userManager.UpdateAsync(user);
        var response = new ResetPasswordResponse
        {
            Email = user.Email
        };

        return Ok(response);
    }

    [HttpGet("get-profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
    {
        var userId = _contextAccessor.HttpContext.User.FindFirst(JwtClaimTypes.Subject)?.Value;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return BadRequest("NOT_FOUND_USER");
        }
        var response = new GetUserProfileResponse
        {
            AccountId = user.Id.ToString(),
            Email = user.Email,
            UserName = user.UserName
        };

        return Ok(response);
    }

    /// <summary>
    /// Đổi mật khẩu cho người dùng, gọi từ backend bằng service token (client credentials) — xem <see cref="ServiceTokenAuthorizeAttribute"/>.
    /// Không tin UserId do backend truyền: đối chiếu với "sub" trong access token của chính user (SubjectToken),
    /// xác minh mật khẩu hiện tại (đếm sai để khoá tài khoản), đổi bằng UserManager rồi thu hồi mọi refresh token.
    /// Tuyệt đối không ghi mật khẩu / token vào log.
    /// </summary>
    [HttpPost("change-password")]
    [ServiceTokenAuthorize(ServiceScopes.ChangePassword)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest model)
    {
        if (model == null
            || string.IsNullOrWhiteSpace(model.UserId)
            || string.IsNullOrEmpty(model.CurrentPassword)
            || string.IsNullOrEmpty(model.NewPassword)
            || string.IsNullOrWhiteSpace(model.SubjectToken))
        {
            return ChangePasswordFail(400, ChangePasswordErrorCodes.InvalidRequest);
        }

        // Danh tính do chính IAM xác minh: token của user phải hợp lệ và "sub" khớp UserId
        var subject = await _tokenValidator.ValidateAccessTokenAsync(model.SubjectToken);
        var subjectId = subject.IsError ? null : subject.Claims?.FirstOrDefault(c => c.Type == JwtClaimTypes.Subject)?.Value;
        if (subjectId == null || !string.Equals(subjectId, model.UserId, StringComparison.Ordinal))
        {
            _logger.LogWarning("Change password: subject token invalid or does not match user {UserId}", model.UserId);
            return ChangePasswordFail(401, ChangePasswordErrorCodes.InvalidSubjectToken);
        }

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null)
        {
            return ChangePasswordFail(404, ChangePasswordErrorCodes.UserNotFound);
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return ChangePasswordFail(423, ChangePasswordErrorCodes.AccountLocked);
        }

        // Kiểm tra mật khẩu hiện tại; lockoutOnFailure: sai nhiều lần thì khoá tài khoản như đăng nhập
        var check = await _signInManager.CheckPasswordSignInAsync(user, model.CurrentPassword, lockoutOnFailure: true);
        if (check.IsLockedOut)
        {
            return ChangePasswordFail(423, ChangePasswordErrorCodes.AccountLocked);
        }
        if (!check.Succeeded)
        {
            _logger.LogWarning("Change password: wrong current password for user {UserId}", model.UserId);
            return ChangePasswordFail(400, ChangePasswordErrorCodes.InvalidCurrentPassword);
        }

        if (model.NewPassword == model.CurrentPassword)
        {
            return ChangePasswordFail(400, ChangePasswordErrorCodes.SamePassword);
        }

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            return ChangePasswordFail(
                400,
                ChangePasswordErrorCodes.PasswordPolicyFailed,
                result.Errors.Select(e => e.Code).ToList());
        }

        // Thu hồi mọi refresh token / grant của user → các thiết bị khác phải đăng nhập lại
        await _persistedGrantService.RemoveAllGrantsAsync(user.Id.ToString(), null, null);

        _logger.LogInformation("Password changed for user {UserId}", user.Id);
        return Ok(new ChangePasswordResponse { Status = true });
    }

    private ObjectResult ChangePasswordFail(int statusCode, string errorCode, System.Collections.Generic.List<string> errors = null)
    {
        var body = new ChangePasswordResponse { Status = false, ErrorCode = errorCode };
        if (errors != null)
        {
            body.Errors = errors;
        }

        return StatusCode(statusCode, body);
    }

    #region Helpers

    private static void SetRegisterProfileIfSupported(UserIdentity user, CreateAccountRequest model)
    {
        SetStringPropertyIfSupported(user, "FullName", model.FullName);
    }

    private static void SetStringPropertyIfSupported(UserIdentity user, string propertyName, string value)
    {
        var property = typeof(UserIdentity).GetProperty(propertyName);
        if (property != null && property.CanWrite && property.PropertyType == typeof(string))
        {
            property.SetValue(user, value);
        }
    }

    private async Task UpdateUserClaimsAsync(string name, UserIdentity user)
    {
        var claims = await _userManager.GetClaimsAsync(user);
        var oldProfile = OpenIdClaimHelpers.ExtractProfileInfo(claims);
        var newProfile = new OpenIdProfile
        {
            Name = name,
            FullName = name,
        };

        var claimsToRemove = OpenIdClaimHelpers.ExtractClaimsToRemove(oldProfile, newProfile);
        var claimsToAdd = OpenIdClaimHelpers.ExtractClaimsToAdd(oldProfile, newProfile);
        var claimsToReplace = OpenIdClaimHelpers.ExtractClaimsToReplace(claims, newProfile);

        await _userManager.RemoveClaimsAsync(user, claimsToRemove);
        await _userManager.AddClaimsAsync(user, claimsToAdd);

        foreach (var pair in claimsToReplace)
        {
            await _userManager.ReplaceClaimAsync(user, pair.Item1, pair.Item2);
        }
    }

    #endregion Helpers
}