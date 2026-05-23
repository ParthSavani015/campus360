using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Campus360.Models;

namespace Campus360.Classes
{
  public class ClsJwt
  {
    private readonly IConfiguration _config;
    private readonly string _secretKey;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _expirationMinutes;

    public ClsJwt(IConfiguration config)
    {
      _config = config;
      // Get JWT settings from configuration, with fallback defaults
      _secretKey = _config["Jwt:SecretKey"] ?? "YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLong";
      _issuer = _config["Jwt:Issuer"] ?? "Campus360";
      _audience = _config["Jwt:Audience"] ?? "Campus360Users";
      _expirationMinutes = int.Parse(_config["Jwt:ExpirationMinutes"] ?? "1440"); // Default 24 hours
    }

    /// <summary>
    /// Generates a JWT token for the authenticated user
    /// </summary>
    public string GenerateToken(UserMaster user)
    {
      var tokenHandler = new JwtSecurityTokenHandler();
      var key = Encoding.UTF8.GetBytes(_secretKey);

      var claims = new List<Claim>
      {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username ?? ""),
        new Claim("UserId", user.Id.ToString()),
        new Claim("Username", user.Username ?? ""),
        new Claim("RoleId", user.RoleId.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
      };

      if (!string.IsNullOrEmpty(user.Name))
      {
        claims.Add(new Claim(ClaimTypes.GivenName, user.Name));
      }

      var tokenDescriptor = new SecurityTokenDescriptor
      {
        Subject = new ClaimsIdentity(claims),
        Expires = DateTime.UtcNow.AddMinutes(_expirationMinutes),
        Issuer = _issuer,
        Audience = _audience,
        SigningCredentials = new SigningCredentials(
          new SymmetricSecurityKey(key),
          SecurityAlgorithms.HmacSha256Signature
        )
      };

      var token = tokenHandler.CreateToken(tokenDescriptor);
      return tokenHandler.WriteToken(token);
    }

    /// <summary>
    /// Validates a JWT token and returns the principal
    /// </summary>
    public ClaimsPrincipal? ValidateToken(string token)
    {
      try
      {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);

        var validationParameters = new TokenValidationParameters
        {
          ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(key),
          ValidateIssuer = true,
          ValidIssuer = _issuer,
          ValidateAudience = true,
          ValidAudience = _audience,
          ValidateLifetime = true,
          ClockSkew = TimeSpan.Zero // No tolerance for expired tokens
        };

        var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
        return principal;
      }
      catch
      {
        return null;
      }
    }

    /// <summary>
    /// Gets user ID from JWT token without full validation (for quick checks)
    /// </summary>
    public int? GetUserIdFromToken(string token)
    {
      try
      {
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(token);
        var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "UserId");
        
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        {
          return userId;
        }
      }
      catch
      {
        // Token is invalid or malformed
      }
      
      return null;
    }
  }
}
