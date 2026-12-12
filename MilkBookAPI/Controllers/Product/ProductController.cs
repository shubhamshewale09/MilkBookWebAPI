using DAL.Product.Interface;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using MilkBookAPI.Authentication;
using Model.Product;
using Model.MasterAppSettings;
using System.Net;

namespace MilkBookAPI.Controllers.Product
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Model.Authentication.Login.LoginFromTypes.Admin, Model.Authentication.Login.LoginFromTypes.App)] // logged in admins and app users can manage products
    public class ProductController : ControllerBase
    {
        private IProductDAL DAL;
        private readonly QueryResponseModel QueryResponseData;
        private ExceptionDetails ExcDetails;

        public ProductController(IProductDAL _DAL, QueryResponseModel _queryResponseData, ExceptionDetails _excDetails)
        {
            DAL = _DAL;
            QueryResponseData = _queryResponseData;
            ExcDetails = _excDetails;
        }

        // Add/Update
        [HttpPost("AddUpdateProduct")]
        public async Task<IActionResult> AddUpdateProduct(ProductModel model)
        {
            try
            {
                var result = await DAL.AddUpdateProduct(model);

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
        [HttpGet("GetProductModel")]
        public async Task<IActionResult> GetProductModel(string ProductKeyID)
        {
            try
            {
                var result = await DAL.GetProductModel(ProductKeyID);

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
        [HttpPost("GetProductList")]
        public async Task<IActionResult> GetProductList(GetListRequestModel request)
        {
            try
            {
                var result = await DAL.GetProductList(request);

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
        [HttpGet("ChangeProductStatus")]
        public async Task<IActionResult> ChangeProductStatus(string ProductKeyID)
        {
            try
            {
                var result = await DAL.ChangeProductStatus(ProductKeyID);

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
        [HttpGet("GetProductLookupList")]
        public async Task<IActionResult> GetProductLookupList()
        {
            try
            {
                var result = await DAL.GetProductLookupList();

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
