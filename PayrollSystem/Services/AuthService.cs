using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using PayrollSystem.Data;
using PayrollSystem.Models;

namespace PayrollSystem.Services
{
    public class AuthService
    {
        private readonly DatabaseHelper _db;
        private readonly IConfiguration _config;

        public AuthService(DatabaseHelper db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public bool Register(RegisterModel model)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            SqlParameter[] parameters = {
                new SqlParameter("@FullName",     model.FullName),
                new SqlParameter("@Email",        model.Email),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Role",         model.Role)
            };

            return _db.ExecuteNonQuery("sp_RegisterUser", parameters) > 0;
        }

        public AuthResponse? Login(LoginModel model)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@Email", model.Email)
            };

            DataTable dt = _db.ExecuteStoredProcedure("sp_GetUserByEmail", parameters);

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            string storedHash = row["PasswordHash"]?.ToString() ?? "";
            bool passValid = BCrypt.Net.BCrypt.Verify(model.Password, storedHash);

            if (!passValid) return null;

            string? fullName = row["FullName"]?.ToString();
            string? role = row["Role"]?.ToString();
            int userId = Convert.ToInt32(row["UserID"]);
            string token = GenerateJwtToken(userId, fullName, model.Email, role);

            return new AuthResponse
            {
                Token = token,
                FullName = fullName,
                Role = role,
                Expiry = DateTime.UtcNow.AddHours(
                               Convert.ToDouble(_config["Jwt:ExpiryHours"]))
            };
        }

        private string GenerateJwtToken(int userId, string? fullName, string? email, string? role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name,           fullName ?? ""),
                new Claim(ClaimTypes.Email,          email    ?? ""),
                new Claim(ClaimTypes.Role,           role     ?? "Employee"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(
                                        Convert.ToDouble(_config["Jwt:ExpiryHours"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}