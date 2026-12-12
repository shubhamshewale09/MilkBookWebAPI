namespace Model.Customer
{
    public class CustomerList
    {
        public string? CustomerKeyID { get; set; }
        public string? CustomerName { get; set; }
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }
        public int? MilkTypeID { get; set; }
        public string? MilkTypeName { get; set; }
        public decimal? RatePerUnit { get; set; }
        public decimal? DailyQuantity { get; set; }
        public string? CreatedOnDate { get; set; }
        public bool? status { get; set; }
    }
}
