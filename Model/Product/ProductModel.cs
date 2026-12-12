using Model.MasterAppSettings;
using System.ComponentModel.DataAnnotations;

namespace Model.Product
{
    public class ProductModel : AddUpdateRequestModel
    {
        public string? ProductKeyID { get; set; }

        [Required]
        public string? ProductName { get; set; }

        [Required]
        public int? UnitID { get; set; }

        [Required]
        public decimal? RatePerUnit { get; set; }
    }
}
