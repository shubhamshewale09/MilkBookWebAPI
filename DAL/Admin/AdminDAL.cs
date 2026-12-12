using DAL.Admin.Interface;
using DAL.MasterAppSettings;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.Data.SqlClient;
using Model.Admin;
using Model.MasterAppSettings;
using System.Data;

namespace DAL.Admin
{
    public class AdminDAL : IAdminDAL
    {
        private readonly SQLDBContext SQLDBContext;

        public AdminDAL(SQLDBContext _SQLDBContext)
        {
            SQLDBContext = _SQLDBContext;
        }

        // Add Update
        public async Task<QueryResponseModel> AddUpdateAdmin(AdminModel model)
        {
            string i;
            try
            {
                string QueryString = "AddUpdate_TB_Admin";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@UserKeyID", model.UserKeyID));
                Parameters.Add(new SqlParameter("@AdminKeyID", model.AdminKeyID));
                Parameters.Add(new SqlParameter("@FullName", model.FullName));
                Parameters.Add(new SqlParameter("@MobileNumber", model.MobileNumber));
                Parameters.Add(new SqlParameter("@EmailID", model.EmailID));
                Parameters.Add(new SqlParameter("@Password", model.Password));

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
        public async Task<QueryResponseModel> GetAdminModel(string AdminKeyID)
        {
            AdminModel obj = new AdminModel();

            try
            {
                string QueryString = "API_GetAdminByID";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@AdminKeyID", AdminKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];

                    obj.AdminKeyID = row["AdminKeyID"] is DBNull ? null : row["AdminKeyID"].ToString();
                    obj.FullName = row["FullName"] is DBNull ? null : row["FullName"].ToString();
                    obj.MobileNumber = row["MobileNumber"] is DBNull ? null : row["MobileNumber"].ToString();
                    obj.EmailID = row["EmailID"] is DBNull ? null : row["EmailID"].ToString();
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

        // Admin List
        public async Task<QueryResponseModel> GetAdminList(GetListRequestModel request)
        {
            int TotalRecordsCount = 0;
            List<AdminList> fmList = new List<AdminList>();
            try
            {
                string QueryString = "API_GetAdminList";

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
                        AdminList EObj = new AdminList();

                        EObj.AdminKeyID = dr["AdminKeyID"] is DBNull ? null : dr["AdminKeyID"].ToString();
                        EObj.FullName = dr["FullName"] is DBNull ? null : dr["FullName"].ToString();
                        EObj.MobileNumber = dr["MobileNumber"] is DBNull ? null : dr["MobileNumber"].ToString();
                        EObj.EmailID = dr["EmailID"] is DBNull ? null : dr["EmailID"].ToString();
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
        public async Task<QueryResponseModel> ChangeAdminStatus(string AdminKeyID)
        {
            string i;
            try
            {
                string QueryString = "Change_TB_Admin_Status";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@AdminKeyID", AdminKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                i = dt.Rows[0]["AdminKeyID"].ToString()!;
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
        public async Task<QueryResponseModel> GetAdminLookupList()
        {
            List<AdminLookupList> AdminList = new List<AdminLookupList>();
            try
            {
                string QueryString = "API_AdminLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        AdminLookupList EObj = new AdminLookupList();

                        EObj.AdminID = dr["AdminID"] is DBNull ? null : Convert.ToInt32(dr["AdminID"]);
                        EObj.AdminKeyID = dr["AdminKeyID"] is DBNull ? null : dr["AdminKeyID"].ToString();
                        EObj.AdminName = dr["AdminName"] is DBNull ? null : dr["AdminName"].ToString();

                        AdminList.Add(EObj);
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
                    DATA = AdminList
                }
            };
            return response;
        }
    }
}
