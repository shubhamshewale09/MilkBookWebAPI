using DAL.Authentication.Login.Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Model.Authentication;
using Model.Authentication.Login;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace MilkBookAPI.Authentication
{
    public class JWTMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AppSettings _appSettings;

        public JWTMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)
        {
            _next = next;
            _appSettings = appSettings.Value;
        }

        public async Task Invoke(HttpContext context, ILoginDAL userService)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null)
                await attachUserToContext(context, userService, token);

            await _next(context);
        }

        private async Task attachUserToContext(HttpContext context, ILoginDAL userService, string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userKeyID = jwtToken.Claims.First(x => x.Type == "id").Value;

                // attach user to context on successful jwt validation (only if the user still exists and is active)
                var loginFrom = jwtToken.Claims.First(x => x.Type == "from").Value;

                var response = await userService.GetUserByID(userKeyID, loginFrom);
                if (response.StatusCode == 200)
                {
                    context.Items["User"] = response.ResponseData as UserModel;
                }
            }
            catch
            {
                // invalid token => no user attached => [Authorize] returns 401
            }
        }
    }
}
