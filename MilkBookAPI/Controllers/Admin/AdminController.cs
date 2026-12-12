using DAL.Admin.Interface;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using MilkBookAPI.Authentication;
using Model.Admin;
using Model.MasterAppSettings;
using System.Net;

namespace MilkBookAPI.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Model.Authentication.Login.LoginFromTypes.Admin)] // only logged in admins can manage admins
    public class AdminController : ControllerBase
    {
        private IAdminDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public AdminController(IAdminDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Add/Update
        [HttpPost("AddUpdateAdmin")]
        public async Task<IActionResult> AddUpdateAdmin(AdminModel model)
        {
            try
            {
                var result = await DAL.AddUpdateAdmin(model);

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
        [HttpGet("GetAdminModel")]
        public async Task<IActionResult> GetAdminModel(string AdminKeyID)
        {
            try
            {
                var result = await DAL.GetAdminModel(AdminKeyID);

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
        [HttpPost("GetAdminList")]
        public async Task<IActionResult> GetAdminList(GetListRequestModel request)
        {
            try
            {
                var result = await DAL.GetAdminList(request);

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
        [HttpGet("ChangeAdminStatus")]
        public async Task<IActionResult> ChangeAdminStatus(string AdminKeyID)
        {
            try
            {
                var result = await DAL.ChangeAdminStatus(AdminKeyID);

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
        [HttpGet("GetAdminLookupList")]
        public async Task<IActionResult> GetAdminLookupList()
        {
            try
            {
                var result = await DAL.GetAdminLookupList();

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
