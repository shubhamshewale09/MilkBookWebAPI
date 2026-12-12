namespace Model.Product
{
    public class ProductList
    {
        public string? ProductKeyID { get; set; }
        public string? ProductName { get; set; }
        public int? UnitID { get; set; }
        public string? UnitName { get; set; }
        public decimal? RatePerUnit { get; set; }
        public string? CreatedOnDate { get; set; }
        public bool? status { get; set; }
    }
}
