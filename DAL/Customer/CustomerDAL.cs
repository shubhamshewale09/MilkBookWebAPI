using DAL.Customer.Interface;
using DAL.MasterAppSettings;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.Data.SqlClient;
using Model.Customer;
using Model.MasterAppSettings;
using System.Data;

namespace DAL.Customer
{
    public class CustomerDAL : ICustomerDAL
    {
        private readonly SQLDBContext SQLDBContext;

        public CustomerDAL(SQLDBContext _SQLDBContext)
        {
            SQLDBContext = _SQLDBContext;
        }

        // Add Update
        public async Task<QueryResponseModel> AddUpdateCustomer(CustomerModel model)
        {
            string i;
            try
            {
                string QueryString = "AddUpdate_TB_Customer";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@UserKeyID", model.UserKeyID));
                Parameters.Add(new SqlParameter("@CustomerKeyID", model.CustomerKeyID));
                Parameters.Add(new SqlParameter("@CustomerName", model.CustomerName));
                Parameters.Add(new SqlParameter("@MobileNumber", model.MobileNumber));
                Parameters.Add(new SqlParameter("@Address", model.Address));
                Parameters.Add(new SqlParameter("@MilkTypeID", model.MilkTypeID));
                Parameters.Add(new SqlParameter("@RatePerUnit", model.RatePerUnit));
                Parameters.Add(new SqlParameter("@DailyQuantity", model.DailyQuantity));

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
        public async Task<QueryResponseModel> GetCustomerModel(string CustomerKeyID)
        {
            CustomerModel obj = new CustomerModel();

            try
            {
                string QueryString = "API_GetCustomerByID";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@CustomerKeyID", CustomerKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];

                    obj.CustomerKeyID = row["CustomerKeyID"] is DBNull ? null : row["CustomerKeyID"].ToString();
                    obj.CustomerName = row["CustomerName"] is DBNull ? null : row["CustomerName"].ToString();
                    obj.MobileNumber = row["MobileNumber"] is DBNull ? null : row["MobileNumber"].ToString();
                    obj.Address = row["Address"] is DBNull ? null : row["Address"].ToString();
                    obj.MilkTypeID = row["MilkTypeID"] is DBNull ? null : Convert.ToInt32(row["MilkTypeID"]);
                    obj.RatePerUnit = row["RatePerUnit"] is DBNull ? null : Convert.ToDecimal(row["RatePerUnit"]);
                    obj.DailyQuantity = row["DailyQuantity"] is DBNull ? null : Convert.ToDecimal(row["DailyQuantity"]);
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

        // Customer List
        public async Task<QueryResponseModel> GetCustomerList(GetListRequestModel request)
        {
            int TotalRecordsCount = 0;
            List<CustomerList> fmList = new List<CustomerList>();
            try
            {
                string QueryString = "API_GetCustomerList";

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
                        CustomerList EObj = new CustomerList();

                        EObj.CustomerKeyID = dr["CustomerKeyID"] is DBNull ? null : dr["CustomerKeyID"].ToString();
                        EObj.CustomerName = dr["CustomerName"] is DBNull ? null : dr["CustomerName"].ToString();
                        EObj.MobileNumber = dr["MobileNumber"] is DBNull ? null : dr["MobileNumber"].ToString();
                        EObj.Address = dr["Address"] is DBNull ? null : dr["Address"].ToString();
                        EObj.MilkTypeID = dr["MilkTypeID"] is DBNull ? null : Convert.ToInt32(dr["MilkTypeID"]);
                        EObj.MilkTypeName = dr["MilkTypeName"] is DBNull ? null : dr["MilkTypeName"].ToString();
                        EObj.RatePerUnit = dr["RatePerUnit"] is DBNull ? null : Convert.ToDecimal(dr["RatePerUnit"]);
                        EObj.DailyQuantity = dr["DailyQuantity"] is DBNull ? null : Convert.ToDecimal(dr["DailyQuantity"]);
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
        public async Task<QueryResponseModel> ChangeCustomerStatus(string CustomerKeyID)
        {
            string i;
            try
            {
                string QueryString = "Change_TB_Customer_Status";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@CustomerKeyID", CustomerKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                i = dt.Rows[0]["CustomerKeyID"].ToString()!;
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
        public async Task<QueryResponseModel> GetCustomerLookupList()
        {
            List<CustomerLookupList> CustomerList = new List<CustomerLookupList>();
            try
            {
                string QueryString = "API_CustomerLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        CustomerLookupList EObj = new CustomerLookupList();

                        EObj.CustomerID = dr["CustomerID"] is DBNull ? null : Convert.ToInt32(dr["CustomerID"]);
                        EObj.CustomerKeyID = dr["CustomerKeyID"] is DBNull ? null : dr["CustomerKeyID"].ToString();
                        EObj.CustomerName = dr["CustomerName"] is DBNull ? null : dr["CustomerName"].ToString();

                        CustomerList.Add(EObj);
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
                    DATA = CustomerList
                }
            };
            return response;
        }
    }
}
