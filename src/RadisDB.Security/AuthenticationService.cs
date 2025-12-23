using RadisDB.Core.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace RadisDB.Security;

public class AuthenticationService
{
    private readonly string? _passwordHash;

    public AuthenticationService(RadisConfiguration config)
    {
        if (!string.IsNullOrEmpty(config.Password))
        {
            _passwordHash = HashPassword(config.Password);
        }
    }

    public bool RequiresAuthentication => _passwordHash != null;

    public bool Authenticate(string password)
    {
        if (_passwordHash == null)
        {
            return true; // No authentication required
        }

        var inputHash = HashPassword(password);
        return inputHash == _passwordHash;
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
