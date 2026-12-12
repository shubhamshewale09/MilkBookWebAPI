using Model.MasterAppSettings;
using System.ComponentModel.DataAnnotations;

namespace Model.User
{
    // NOTE: UserKeyID (inherited from AddUpdateRequestModel) is the logged in admin doing the operation,
    // AppUserKeyID is the key of the TB_User record being added / updated.
    public class UserModel : AddUpdateRequestModel
    {
        public string? AppUserKeyID { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required]
        public string? MobileNumber { get; set; }
        public string? EmailID { get; set; }

        // Required while adding. While updating, leave empty to keep the old password.
        public string? Password { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessAddress { get; set; }
    }
}
