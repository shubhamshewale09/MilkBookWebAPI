using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Model.Authentication.Login;

namespace MilkBookAPI.Authentication
{
    /// <summary>
    /// [Authorize]                            -> any logged-in account (valid JWT)
    /// [Authorize(LoginFromTypes.Admin)]      -> only accounts that logged in from the given source(s) (Admin / App)
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _loginFrom;

        public AuthorizeAttribute(params string[] loginFrom)
        {
            _loginFrom = loginFrom;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.Items["User"] as UserModel;
            if (user == null)
            {
                // not logged in
                context.Result = new JsonResult(new { message = "Unauthorized" })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            if (_loginFrom.Length > 0 && !_loginFrom.Contains(user.LoginFrom))
            {
                // logged in but login source not allowed
                context.Result = new JsonResult(new { message = "Forbidden" })
                { StatusCode = StatusCodes.Status403Forbidden };
            }
        }
    }
}
