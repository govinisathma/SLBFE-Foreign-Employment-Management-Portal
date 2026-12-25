using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;

namespace SLBFE_Client.Helpers
{
    public static class JwtHelper
    {
        public static string? GetRole(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var roleClaim = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Role ||
                c.Type.EndsWith("/role") ||
                c.Type.Contains("role"));

            return roleClaim?.Value;
        }
    }
}