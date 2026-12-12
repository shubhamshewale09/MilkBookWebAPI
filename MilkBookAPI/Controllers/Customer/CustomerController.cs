using DAL.Customer.Interface;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using MilkBookAPI.Authentication;
using Model.Customer;
using Model.MasterAppSettings;
using System.Net;

namespace MilkBookAPI.Controllers.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Model.Authentication.Login.LoginFromTypes.Admin, Model.Authentication.Login.LoginFromTypes.App)] // logged in admins and app users can manage customers
    public class CustomerController : ControllerBase
    {
        private ICustomerDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public CustomerController(ICustomerDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Add/Update
        [HttpPost("AddUpdateCustomer")]
        public async Task<IActionResult> AddUpdateCustomer(CustomerModel model)
        {
            try
            {
                var result = await DAL.AddUpdateCustomer(model);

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
        [HttpGet("GetCustomerModel")]
        public async Task<IActionResult> GetCustomerModel(string CustomerKeyID)
        {
            try
            {
                var result = await DAL.GetCustomerModel(CustomerKeyID);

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
        [HttpPost("GetCustomerList")]
        public async Task<IActionResult> GetCustomerList(GetListRequestModel request)
        {
            try
            {
                var result = await DAL.GetCustomerList(request);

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
        [HttpGet("ChangeCustomerStatus")]
        public async Task<IActionResult> ChangeCustomerStatus(string CustomerKeyID)
        {
            try
            {
                var result = await DAL.ChangeCustomerStatus(CustomerKeyID);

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
        [HttpGet("GetCustomerLookupList")]
        public async Task<IActionResult> GetCustomerLookupList()
        {
            try
            {
                var result = await DAL.GetCustomerLookupList();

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
