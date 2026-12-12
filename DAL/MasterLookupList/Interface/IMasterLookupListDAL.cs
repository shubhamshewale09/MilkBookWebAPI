using Model.MasterAppSettings;

namespace DAL.MasterLookupList.Interface
{
    public interface IMasterLookupListDAL
    {
        Task<QueryResponseModel> GetUnitLookupList();
        Task<QueryResponseModel> GetMilkTypeLookupList();
    }
}
