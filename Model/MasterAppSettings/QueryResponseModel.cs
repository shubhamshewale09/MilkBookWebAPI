namespace Model.MasterAppSettings
{
    public class QueryResponseModel
    {
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public int TotalCount { get; set; }
        public dynamic? ResponseData { get; set; }
    }
}
