using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskBoard.Models.Model;

namespace TaskBoard.Helper
{
    public class JwtHelper
    {
        private readonly IConfiguration configuration;
        public JwtHelper(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public string GenerateToken(Users user)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);

            var claims = new List<Claim>
            {
                new Claim("userId",        user.Id.ToString()),
                new Claim("emailaddress",  user.Email),
                new Claim("name",          user.Name),
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryInMinutes"])),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(secretKey),SecurityAlgorithms.HmacSha256)
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}