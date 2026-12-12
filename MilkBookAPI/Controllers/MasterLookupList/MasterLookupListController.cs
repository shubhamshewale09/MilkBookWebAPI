using DAL.MasterLookupList.Interface;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using MilkBookAPI.Authentication;
using Model.MasterAppSettings;
using System.Net;

namespace MilkBookAPI.Controllers.MasterLookupList
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // any logged in account (Admin / App) can read the master lookup lists
    public class MasterLookupListController : ControllerBase
    {
        private IMasterLookupListDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public MasterLookupListController(IMasterLookupListDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Unit Look up List
        [HttpGet("GetUnitLookupList")]
        public async Task<IActionResult> GetUnitLookupList()
        {
            try
            {
                var result = await DAL.GetUnitLookupList();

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

        // Milk Type Look up List
        [HttpGet("GetMilkTypeLookupList")]
        public async Task<IActionResult> GetMilkTypeLookupList()
        {
            try
            {
                var result = await DAL.GetMilkTypeLookupList();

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
