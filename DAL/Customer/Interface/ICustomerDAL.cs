using Model.Customer;
using Model.MasterAppSettings;

namespace DAL.Customer.Interface
{
    public interface ICustomerDAL
    {
        Task<QueryResponseModel> AddUpdateCustomer(CustomerModel model);
        Task<QueryResponseModel> GetCustomerModel(string CustomerKeyID);
        Task<QueryResponseModel> GetCustomerList(GetListRequestModel request);
        Task<QueryResponseModel> ChangeCustomerStatus(string CustomerKeyID);
        Task<QueryResponseModel> GetCustomerLookupList();
    }
}
