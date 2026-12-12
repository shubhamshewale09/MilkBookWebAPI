using DAL.MasterLookupList.Interface;
using DAL.MasterAppSettings;
using Microsoft.Data.SqlClient;
using Model.MasterLookupList;
using Model.MasterAppSettings;
using System.Data;

namespace DAL.MasterLookupList
{
    public class MasterLookupListDAL : IMasterLookupListDAL
    {
        private readonly SQLDBContext SQLDBContext;

        public MasterLookupListDAL(SQLDBContext _SQLDBContext)
        {
            SQLDBContext = _SQLDBContext;
        }

        // Unit Look up List
        public async Task<QueryResponseModel> GetUnitLookupList()
        {
            List<UnitLookupList> UnitList = new List<UnitLookupList>();
            try
            {
                string QueryString = "API_UnitLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        UnitLookupList EObj = new UnitLookupList();

                        EObj.UnitID = dr["UnitID"] is DBNull ? null : Convert.ToInt32(dr["UnitID"]);
                        EObj.UnitKeyID = dr["UnitKeyID"] is DBNull ? null : dr["UnitKeyID"].ToString();
                        EObj.UnitName = dr["UnitName"] is DBNull ? null : dr["UnitName"].ToString();

                        UnitList.Add(EObj);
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
                    DATA = UnitList
                }
            };
            return response;
        }

        // Milk Type Look up List
        public async Task<QueryResponseModel> GetMilkTypeLookupList()
        {
            List<MilkTypeLookupList> MilkTypeList = new List<MilkTypeLookupList>();
            try
            {
                string QueryString = "API_MilkTypeLookupList";

                var Parameters = new List<SqlParameter>();

                DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
                DataTable dt = ds.Tables[0];

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        MilkTypeLookupList EObj = new MilkTypeLookupList();

                        EObj.MilkTypeID = dr["MilkTypeID"] is DBNull ? null : Convert.ToInt32(dr["MilkTypeID"]);
                        EObj.MilkTypeKeyID = dr["MilkTypeKeyID"] is DBNull ? null : dr["MilkTypeKeyID"].ToString();
                        EObj.MilkTypeName = dr["MilkTypeName"] is DBNull ? null : dr["MilkTypeName"].ToString();

                        MilkTypeList.Add(EObj);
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
                    DATA = MilkTypeList
                }
            };
            return response;
        }
    }
}
