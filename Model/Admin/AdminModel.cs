using Model.MasterAppSettings;
using System.ComponentModel.DataAnnotations;

namespace Model.Admin
{
    public class AdminModel : AddUpdateRequestModel
    {
        public string? AdminKeyID { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required]
        public string? MobileNumber { get; set; }
        public string? EmailID { get; set; }

        // Required while adding. While updating, leave empty to keep the old password.
        public string? Password { get; set; }
    }
}
