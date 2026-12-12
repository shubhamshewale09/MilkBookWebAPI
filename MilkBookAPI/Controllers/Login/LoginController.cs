using DAL.Authentication.Login.Interface;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using Model.Authentication.Login;
using Model.MasterAppSettings;
using System.Net;

namespace MilkBookAPI.Controllers.Login
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private ILoginDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public LoginController(ILoginDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Single login API. LoginFrom = "Admin" -> TB_Admin, "App" -> TB_User
        [HttpPost]
        public async Task<IActionResult> Authenticate(LoginModel model)
        {
            try
            {
                var response = await DAL.Authenticate(model);
                if (response.StatusCode != 200)
                    return BadRequest(response);

                response.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(response);
            }
            catch (Exception ex)
            {
                QueryResponseData.ErrorMessage = ex.Message;
                ExcDetails = ExcDetails.GetExceptionDetails(ex);
                QueryResponseData.StatusCode = ExcDetails.StatusCode;

                return StatusCode(QueryResponseData.StatusCode, QueryResponseData);
            }
        }
    }
}
