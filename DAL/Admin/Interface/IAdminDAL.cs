using Model.Admin;
using Model.MasterAppSettings;

namespace DAL.Admin.Interface
{
    public interface IAdminDAL
    {
        Task<QueryResponseModel> AddUpdateAdmin(AdminModel model);
        Task<QueryResponseModel> GetAdminModel(string AdminKeyID);
        Task<QueryResponseModel> GetAdminList(GetListRequestModel request);
        Task<QueryResponseModel> ChangeAdminStatus(string AdminKeyID);
        Task<QueryResponseModel> GetAdminLookupList();
    }
}
