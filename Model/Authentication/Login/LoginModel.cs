using System.ComponentModel.DataAnnotations;

namespace Model.Authentication.Login
{
    public static class LoginFromTypes
    {
        public const string Admin = "Admin"; // looked up in TB_Admin
        public const string App = "App";     // looked up in TB_User
    }

    public class LoginModel
    {
        [Required]
        public string MobileNumber { get; set; } = string.Empty; // User Name To login

        [Required]
        public string Password { get; set; } = string.Empty; // User Password To login

        [Required]
        [RegularExpression("^(Admin|App)$", ErrorMessage = "LoginFrom must be 'Admin' or 'App'.")]
        public string LoginFrom { get; set; } = string.Empty; // Admin / App
    }
}
