using Model.Product;
using Model.MasterAppSettings;

namespace DAL.Product.Interface
{
    public interface IProductDAL
    {
        Task<QueryResponseModel> AddUpdateProduct(ProductModel model);
        Task<QueryResponseModel> GetProductModel(string ProductKeyID);
        Task<QueryResponseModel> GetProductList(GetListRequestModel request);
        Task<QueryResponseModel> ChangeProductStatus(string ProductKeyID);
        Task<QueryResponseModel> GetProductLookupList();
    }
}
