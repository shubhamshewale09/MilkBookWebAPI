namespace Model.Authentication.Login
{
    public class LoginResponseModel
    {
        public string? UserKeyID { get; set; }
        public string? UserName { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailID { get; set; }
        public string? LoginFrom { get; set; } // Admin / App

        public bool? Status { get; set; }
        public string? CreatedOnDate { get; set; }
        public string? Token { get; set; } // JWT Token generated while login.
    }
}
