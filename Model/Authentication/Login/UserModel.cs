namespace Model.Authentication.Login
{
    /// <summary>
    /// Authenticated user attached to HttpContext by the JWT middleware.
    /// </summary>
    public class UserModel
    {
        public int UserID { get; set; }
        public string? UserKeyID { get; set; }
        public string? UserName { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailID { get; set; }
        public string LoginFrom { get; set; } = string.Empty; // Admin / App
    }
}
