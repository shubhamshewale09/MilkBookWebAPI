using DAL.MasterAppSettings.ExceptionHandling;
using DAL.User.Interface;
using Microsoft.AspNetCore.Mvc;
using Model.MasterAppSettings;
using Model.User;
using System.Net;

namespace MilkBookAPI.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IUserDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public UserController(IUserDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Add/Update
        [HttpPost("AddUpdateUser")]
        public async Task<IActionResult> AddUpdateUser(UserModel model)
        {
            try
            {
                var result = await DAL.AddUpdateUser(model);

                result.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(result);
            }
            catch (Exception ex)
            {
                QueryResponseData.ErrorMessage = ex.Message;
                ExcDetails = ExcDetails.GetExceptionDetails(ex);
                QueryResponseData.StatusCode = ExcDetails.StatusCode;

                return StatusCode(QueryResponseData.StatusCode, QueryResponseData);
            }
        }

        // Get Model By Id
      
        [HttpGet("GetUserModel")]
        public async Task<IActionResult> GetUserModel(string AppUserKeyID)
        {
            try
            {
                var result = await DAL.GetUserModel(AppUserKeyID);

                result.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(result);
            }
            catch (Exception ex)
            {
                QueryResponseData.ErrorMessage = ex.Message;
                ExcDetails = ExcDetails.GetExceptionDetails(ex);
                QueryResponseData.StatusCode = ExcDetails.StatusCode;

                return StatusCode(QueryResponseData.StatusCode, QueryResponseData);
            }
        }

        // Get List
       
        [HttpPost("GetUserList")]

        public async Task<IActionResult> GetUserList(GetListRequestModel request)
        {
            try
            {
                var result = await DAL.GetUserList(request);

                result.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(result);
            }
            catch (Exception ex)
            {
                QueryResponseData.ErrorMessage = ex.Message;
                ExcDetails = ExcDetails.GetExceptionDetails(ex);
                QueryResponseData.StatusCode = ExcDetails.StatusCode;

                return StatusCode(QueryResponseData.StatusCode, QueryResponseData);
            }
        }

        // Change Status
        [HttpGet("ChangeUserStatus")]
        public async Task<IActionResult> ChangeUserStatus(string AppUserKeyID)
        {
            try
            {
                var result = await DAL.ChangeUserStatus(AppUserKeyID);

                result.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(result);
            }
            catch (Exception ex)
            {
                QueryResponseData.ErrorMessage = ex.Message;
                ExcDetails = ExcDetails.GetExceptionDetails(ex);
                QueryResponseData.StatusCode = ExcDetails.StatusCode;

                return StatusCode(QueryResponseData.StatusCode, QueryResponseData);
            }
        }

        // Look up List
        [HttpGet("GetUserLookupList")]
        public async Task<IActionResult> GetUserLookupList()
        {
            try
            {
                var result = await DAL.GetUserLookupList();

                result.StatusCode = Convert.ToInt32(HttpStatusCode.OK);
                return Ok(result);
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
