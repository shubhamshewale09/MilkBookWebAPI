using Model.Authentication.Login;
using Model.MasterAppSettings;

namespace DAL.Authentication.Login.Interface
{
    public interface ILoginDAL
    {
        Task<QueryResponseModel> Authenticate(LoginModel model);

        /// <summary>
        /// Gets an active account by key from TB_Admin (loginFrom = Admin) or TB_User (loginFrom = App).
        /// ResponseData is a <see cref="UserModel"/> (StatusCode 200), or StatusCode 404 when not found / deactivated.
        /// </summary>
        Task<QueryResponseModel> GetUserByID(string userKeyID, string loginFrom);
    }
}
