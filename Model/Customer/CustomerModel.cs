using Model.MasterAppSettings;
using System.ComponentModel.DataAnnotations;

namespace Model.Customer
{
    public class CustomerModel : AddUpdateRequestModel
    {
        public string? CustomerKeyID { get; set; }

        [Required]
        public string? CustomerName { get; set; }

        [Required]
        public string? MobileNumber { get; set; }
        public string? Address { get; set; }

        [Required]
        public int? MilkTypeID { get; set; }

        [Required]
        public decimal? RatePerUnit { get; set; }

        [Required]
        public decimal? DailyQuantity { get; set; }
    }
}
