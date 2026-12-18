using IAM.STS.Identity.Models;
using IAM.STS.Identity.Services;
using IdentityModel.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;

namespace IAM.STS.Identity.Controllers
{
    [Route("api/token")]
    [ApiController]
    [AllowAnonymous]
    public class TokenController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenProvider _tokenProvider;
        public TokenController(HttpClient httpClient, ITokenProvider tokenProvider)
        {
            _httpClient = httpClient;
            _tokenProvider = tokenProvider;
        }


        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModelRequest request)
        {
            var refreshTokenFromCookie = Request.Cookies["refresh_token"];
            var tokenResponse = await _tokenProvider.RequestRefreshTokenAsync(refreshTokenFromCookie, request.ClientId);

            if (tokenResponse.IsError)
            {
                return BadRequest(tokenResponse.Error);
            }

            //Response.Cookies.Append("access_token", tokenResponse.AccessToken, new CookieOptions
            //{
            //    HttpOnly = true,
            //    Secure = true,
            //    SameSite = SameSiteMode.None
            //});

            Response.Cookies.Append("refresh_token", tokenResponse.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });

            return Ok(new
            {
                access_token = tokenResponse.AccessToken,
                //refresh_token = tokenResponse.RefreshToken
            });
        }
        
        
        [HttpPost("get-token")]
        public async Task<IActionResult> GetAuthorizationCodeToken([FromForm] AuthorizationCodeTokenRequest tokenRequest)
        {
            var tokenResponse = await _tokenProvider.RequestTokenAsync(tokenRequest);

            if (tokenResponse.IsError)
            {
                return BadRequest(tokenResponse.Error);
            }

            // Lưu token vào cookie nếu cần
            //Response.Cookies.Append("access_token", tokenResponse.AccessToken, new CookieOptions
            //{
            //    HttpOnly = true,
            //    Secure = true,
            //    SameSite = SameSiteMode.None
            //});

            Response.Cookies.Append("refresh_token", tokenResponse.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });

            return Ok(new
            {
                access_token = tokenResponse.AccessToken,
                //refresh_token = tokenResponse.RefreshToken
            });
        }
    }
}
