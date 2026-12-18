
using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading.Tasks;

namespace IAM.STS.Identity.Services
{
    public class IdentityHost
    {
        public string Host { get; set; }
    };

    public interface ITokenProvider
    {
        Task<TokenResponse> RequestTokenAsync(AuthorizationCodeTokenRequest tokenRequest);
        Task<TokenResponse> RequestRefreshTokenAsync(string refreshToken, string clientId);
    }

    public class TokenProvider : ITokenProvider
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public readonly IdentityHost _identityHost;
        public TokenProvider(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IOptions<IdentityHost> options)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _identityHost = options.Value;
        }

        public async Task<TokenResponse> RequestRefreshTokenAsync(string refreshToken, string clientId)
        {
            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.BaseAddress = new System.Uri($"{_identityHost.Host}/connect/token");

                var tokenResponse = await httpClient.RequestRefreshTokenAsync(new RefreshTokenRequest
                {
                    GrantType = "refresh_token",
                    ClientId = clientId,
                    RefreshToken = refreshToken
                });

                return tokenResponse;
            }
            catch (System.Exception)
            {

                throw;
            }
        }

        public async Task<TokenResponse> RequestTokenAsync(AuthorizationCodeTokenRequest tokenRequest)
        {
            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.BaseAddress = new System.Uri($"{_identityHost.Host}/connect/token");

                var tokenResponse = await httpClient.RequestAuthorizationCodeTokenAsync(new AuthorizationCodeTokenRequest
                {
                    ClientId = tokenRequest.ClientId,
                    Code = tokenRequest.Code,
                    RedirectUri = tokenRequest.RedirectUri,
                    CodeVerifier = tokenRequest.CodeVerifier,
                });
                return tokenResponse;
            }
            catch (System.Exception)
            {
                throw;
            }
        }
    }
}
