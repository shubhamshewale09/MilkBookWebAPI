using DAL.Product.Interface;
using DAL.MasterAppSettings;
using DAL.MasterAppSettings.ExceptionHandling;
using Microsoft.Data.SqlClient;
using Model.Product;
using Model.MasterAppSettings;
using System.Data;

namespace DAL.Product
{
    public class ProductDAL : IProductDAL
    {
        private readonly SQLDBContext SQLDBContext;

        public ProductDAL(SQLDBContext _SQLDBContext)
        {
            SQLDBContext = _SQLDBContext;
        }

        // Add Update
        public async Task<QueryResponseModel> AddUpdateProduct(ProductModel model)
        {
            string i;
            try
            {
                string QueryString = "AddUpdate_TB_Product";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@UserKeyID", model.UserKeyID));
                Parameters.Add(new SqlParameter("@ProductKeyID", model.ProductKeyID));
                Parameters.Add(new SqlParameter("@ProductName", model.ProductName));
                Parameters.Add(new SqlParameter("@UnitID", model.UnitID));
                Parameters.Add(new SqlParameter("@RatePerUnit", model.RatePerUnit));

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
        public async Task<QueryResponseModel> GetProductModel(string ProductKeyID)
        {
            ProductModel obj = new ProductModel();

            try
            {
                string QueryString = "API_GetProductByID";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@ProductKeyID", ProductKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];

                    obj.ProductKeyID = row["ProductKeyID"] is DBNull ? null : row["ProductKeyID"].ToString();
                    obj.ProductName = row["ProductName"] is DBNull ? null : row["ProductName"].ToString();
                    obj.UnitID = row["UnitID"] is DBNull ? null : Convert.ToInt32(row["UnitID"]);
                    obj.RatePerUnit = row["RatePerUnit"] is DBNull ? null : Convert.ToDecimal(row["RatePerUnit"]);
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

        // Product List
        public async Task<QueryResponseModel> GetProductList(GetListRequestModel request)
        {
            int TotalRecordsCount = 0;
            List<ProductList> fmList = new List<ProductList>();
            try
            {
                string QueryString = "API_GetProductList";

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
                        ProductList EObj = new ProductList();

                        EObj.ProductKeyID = dr["ProductKeyID"] is DBNull ? null : dr["ProductKeyID"].ToString();
                        EObj.ProductName = dr["ProductName"] is DBNull ? null : dr["ProductName"].ToString();
                        EObj.UnitID = dr["UnitID"] is DBNull ? null : Convert.ToInt32(dr["UnitID"]);
                        EObj.UnitName = dr["UnitName"] is DBNull ? null : dr["UnitName"].ToString();
                        EObj.RatePerUnit = dr["RatePerUnit"] is DBNull ? null : Convert.ToDecimal(dr["RatePerUnit"]);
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
        public async Task<QueryResponseModel> ChangeProductStatus(string ProductKeyID)
        {
            string i;
            try
            {
                string QueryString = "Change_TB_Product_Status";
                var Parameters = new List<SqlParameter>();
                Parameters.Add(new SqlParameter("@ProductKeyID", ProductKeyID));

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                i = dt.Rows[0]["ProductKeyID"].ToString()!;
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
        public async Task<QueryResponseModel> GetProductLookupList()
        {
            List<ProductLookupList> ProductList = new List<ProductLookupList>();
            try
            {
                string QueryString = "API_ProductLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        ProductLookupList EObj = new ProductLookupList();

                        EObj.ProductID = dr["ProductID"] is DBNull ? null : Convert.ToInt32(dr["ProductID"]);
                        EObj.ProductKeyID = dr["ProductKeyID"] is DBNull ? null : dr["ProductKeyID"].ToString();
                        EObj.ProductName = dr["ProductName"] is DBNull ? null : dr["ProductName"].ToString();

                        ProductList.Add(EObj);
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
                    DATA = ProductList
                }
            };
            return response;
        }
    }
}
