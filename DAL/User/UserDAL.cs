using DAL.User.Interface;
using DAL.MasterAppSettings;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.Data.SqlClient;
using Model.User;
using Model.MasterAppSettings;
using System.Data;

namespace DAL.User
{
    public class UserDAL : IUserDAL
    {
        private readonly SQLDBContext SQLDBContext;

        public UserDAL(SQLDBContext _SQLDBContext)
        {
            SQLDBContext = _SQLDBContext;
        }

        // Add Update
        public async Task<QueryResponseModel> AddUpdateUser(UserModel model)
        {
            string i;
            try
            {
                string QueryString = "AddUpdate_TB_User";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@UserKeyID", model.UserKeyID));
                Parameters.Add(new SqlParameter("@AppUserKeyID", model.AppUserKeyID));
                Parameters.Add(new SqlParameter("@FullName", model.FullName));
                Parameters.Add(new SqlParameter("@MobileNumber", model.MobileNumber));
                Parameters.Add(new SqlParameter("@EmailID", model.EmailID));
                Parameters.Add(new SqlParameter("@Password", model.Password));
                Parameters.Add(new SqlParameter("@BusinessName", model.BusinessName));
                Parameters.Add(new SqlParameter("@BusinessAddress", model.BusinessAddress));

                i = await SQLDBContext.AddUpdateDeleteData(QueryString, Parameters, true);
            }
            catch (Exception ex)
            {
                var translated = SqlErrorMessageHandler.Translate(ex);
                if (translated != ex)
                {
                    throw translated;
                }
                throw;
            }

            QueryResponseModel response = new QueryResponseModel
            {
                ResponseData = new
                {
                    DATA = i
                }
            };
            return response;
        }

        // Get Model
        public async Task<QueryResponseModel> GetUserModel(string AppUserKeyID)
        {
            UserModel obj = new UserModel();

            try
            {
                string QueryString = "API_GetUserByID";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@AppUserKeyID", AppUserKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];

                    obj.AppUserKeyID = row["UserKeyID"] is DBNull ? null : row["UserKeyID"].ToString();
                    obj.FullName = row["FullName"] is DBNull ? null : row["FullName"].ToString();
                    obj.MobileNumber = row["MobileNumber"] is DBNull ? null : row["MobileNumber"].ToString();
                    obj.EmailID = row["EmailID"] is DBNull ? null : row["EmailID"].ToString();
                    obj.BusinessName = row["BusinessName"] is DBNull ? null : row["BusinessName"].ToString();
                    obj.BusinessAddress = row["BusinessAddress"] is DBNull ? null : row["BusinessAddress"].ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }

            QueryResponseModel response = new QueryResponseModel
            {
                ResponseData = new
                {
                    DATA = obj
                }
            };
            return response;
        }

        // User List
        public async Task<QueryResponseModel> GetUserList(GetListRequestModel request)
        {
            int TotalRecordsCount = 0;
            List<UserList> fmList = new List<UserList>();
            try
            {
                string QueryString = "API_GetUserList";

                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@PageNo", request.PageNo));
                Parameters.Add(new SqlParameter("@PageSize", request.PageSize));
                Parameters.Add(new SqlParameter("@SearchKeyword", request.SearchKeyword));
                Parameters.Add(new SqlParameter("@FromDate", request.FromDate));
                Parameters.Add(new SqlParameter("@ToDate", request.ToDate));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    TotalRecordsCount = Convert.ToInt32(dt.Rows[0]["TotalCount"]);
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserList EObj = new UserList();

                        EObj.AppUserKeyID = dr["UserKeyID"] is DBNull ? null : dr["UserKeyID"].ToString();
                        EObj.FullName = dr["FullName"] is DBNull ? null : dr["FullName"].ToString();
                        EObj.MobileNumber = dr["MobileNumber"] is DBNull ? null : dr["MobileNumber"].ToString();
                        EObj.EmailID = dr["EmailID"] is DBNull ? null : dr["EmailID"].ToString();
                        EObj.BusinessName = dr["BusinessName"] is DBNull ? null : dr["BusinessName"].ToString();
                        EObj.BusinessAddress = dr["BusinessAddress"] is DBNull ? null : dr["BusinessAddress"].ToString();
                        EObj.CreatedOnDate = dr["CreatedOnDate"] is DBNull ? null : dr["CreatedOnDate"].ToString();
                        EObj.status = dr["status"] is DBNull ? (bool?)null : Convert.ToBoolean(dr["status"]);
                        fmList.Add(EObj);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            QueryResponseModel response = new QueryResponseModel
            {
                ResponseData = new
                {
                    DATA = fmList
                },
                TotalCount = TotalRecordsCount
            };
            return response;
        }

        // Change Status
        public async Task<QueryResponseModel> ChangeUserStatus(string AppUserKeyID)
        {
            string i;
            try
            {
                string QueryString = "Change_TB_User_Status";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@AppUserKeyID", AppUserKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                i = dt.Rows[0]["UserKeyID"].ToString()!;
            }
            catch (Exception ex)
            {
                var translated = SqlErrorMessageHandler.Translate(ex);
                if (translated != ex)
                {
                    throw translated;
                }
                throw;
            }

            QueryResponseModel response = new QueryResponseModel
            {
                ResponseData = new
                {
                    DATA = i
                }
            };
            return response;
        }

        // Look up List
        public async Task<QueryResponseModel> GetUserLookupList()
        {
            List<UserLookupList> UserList = new List<UserLookupList>();
            try
            {
                string QueryString = "API_UserLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UserLookupList EObj = new UserLookupList();

                        EObj.UserID = dr["UserID"] is DBNull ? null : Convert.ToInt32(dr["UserID"]);
                        EObj.AppUserKeyID = dr["UserKeyID"] is DBNull ? null : dr["UserKeyID"].ToString();
                        EObj.UserName = dr["UserName"] is DBNull ? null : dr["UserName"].ToString();

                        UserList.Add(EObj);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            QueryResponseModel response = new QueryResponseModel
            {
                ResponseData = new
                {
                    DATA = UserList
                }
            };
            return response;
        }
    }
}
