using DAL.Authentication.Login.Interface;
using DAL.MasterAppSettings;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Model.Authentication;
using Model.Authentication.Login;
using Model.MasterAppSettings;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DAL.Authentication.Login
{
    public class LoginDAL : ILoginDAL
    {
        private readonly AppSettings _appSettings;
        private readonly SQLDBContext SQLDBContext;

        public LoginDAL(IOptions<AppSettings> appSettings, SQLDBContext _SQLDBContext)
        {
            _appSettings = appSettings.Value;
            SQLDBContext = _SQLDBContext;
        }

        // Login
        public async Task<QueryResponseModel> Authenticate(LoginModel model)
        {
            string QueryString = "API_UserLogin";

            var Parameters = new List<SqlParameter>();
            Parameters.Add(new SqlParameter("@MobileNumber", model.MobileNumber));
            Parameters.Add(new SqlParameter("@Password", model.Password));
            Parameters.Add(new SqlParameter("@LoginFrom", model.LoginFrom));

            DataSet ds = await SQLDBContext.GetDataFromDataSet(QueryString, Parameters, true);
            DataTable dt = ds.Tables[0];

            // UserID = 0 => login failed, ErrorMessage holds the reason
            if (dt.Rows.Count == 0 || Convert.ToInt32(dt.Rows[0]["UserID"]) == 0)
            {
                return new QueryResponseModel
                {
                    StatusCode = 400,
                    ErrorMessage = dt.Rows.Count == 0 || dt.Rows[0]["ErrorMessage"] == DBNull.Value
                        ? "An error occurred during authentication."
                        : dt.Rows[0]["ErrorMessage"].ToString(),
                    ResponseData = null
                };
            }

            LoginResponseModel LRObj = new LoginResponseModel();
            DataRow row = dt.Rows[0];

            LRObj.UserKeyID = row["UserKeyID"] is DBNull ? null : row["UserKeyID"].ToString();
            LRObj.UserName = row["UserName"] is DBNull ? null : row["UserName"].ToString();
            LRObj.MobileNumber = row["MobileNumber"] is DBNull ? null : row["MobileNumber"].ToString();
            LRObj.EmailID = row["EmailID"] is DBNull ? null : row["EmailID"].ToString();
            LRObj.LoginFrom = model.LoginFrom;
            LRObj.Status = row["Status"] is DBNull ? null : Convert.ToBoolean(row["Status"]);
            LRObj.CreatedOnDate = row["CreatedOnDate"] is DBNull ? null : row["CreatedOnDate"].ToString();

            if (LRObj.Status == true && LRObj.UserKeyID != null)
            {
                LRObj.Token = generateJwtToken(LRObj.UserKeyID, model.LoginFrom);
            }

            return new QueryResponseModel
            {
                StatusCode = 200,
                ResponseData = new
                {
                    DATA = LRObj
                }
            };
        }

        // Used by JWT middleware to attach the user to the HttpContext
        public async Task<QueryResponseModel> GetUserByID(string userKeyID, string loginFrom)
        {
            var Parameters = new List<SqlParameter>();
            Parameters.Add(new SqlParameter("@UserKeyID", userKeyID));
            Parameters.Add(new SqlParameter("@LoginFrom", loginFrom));

            DataSet ds = await SQLDBContext.GetDataFromDataSet("API_GetLoggedInUser", Parameters, true);
            DataTable dt = ds.Tables[0];

            if (dt.Rows.Count == 0)
            {
                return new QueryResponseModel { StatusCode = 404, ErrorMessage = "User not found.", ResponseData = null };
            }

            DataRow row = dt.Rows[0];
            UserModel user = new UserModel
            {
                UserID = Convert.ToInt32(row["UserID"]),
                UserKeyID = row["UserKeyID"].ToString(),
                UserName = row["UserName"] is DBNull ? null : row["UserName"].ToString(),
                MobileNumber = row["MobileNumber"] is DBNull ? null : row["MobileNumber"].ToString(),
                EmailID = row["EmailID"] is DBNull ? null : row["EmailID"].ToString(),
                LoginFrom = loginFrom
            };

            return new QueryResponseModel { StatusCode = 200, ResponseData = user };
        }

        /// <summary>
        /// Generates a JSON Web Token (JWT) upon successful login.
        /// The token is signed using HMAC SHA-256 and is valid for 7 days.
        /// </summary>
        private string generateJwtToken(string Id, string loginFrom)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("id", Id), new Claim("from", loginFrom) }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
