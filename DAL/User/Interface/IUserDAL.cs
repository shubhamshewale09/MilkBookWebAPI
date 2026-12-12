using Model.User;
using Model.MasterAppSettings;

namespace DAL.User.Interface
{
    public interface IUserDAL
    {
        Task<QueryResponseModel> AddUpdateUser(UserModel model);
        Task<QueryResponseModel> GetUserModel(string AppUserKeyID);
        Task<QueryResponseModel> GetUserList(GetListRequestModel request);
        Task<QueryResponseModel> ChangeUserStatus(string AppUserKeyID);
        Task<QueryResponseModel> GetUserLookupList();
    }
}
