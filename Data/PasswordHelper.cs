using System.Security.Cryptography;
using System.Text;

namespace CoachPulseAI.Data;

public static class PasswordHelper
{
    private const int Iterations = 210_000;
    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool VerifyPassword(string password, string stored)
    {
        if (stored.StartsWith("PBKDF2$", StringComparison.Ordinal))
        {
            try
            {
                var p = stored.Split('$');
                var iterations = int.Parse(p[1]);
                var salt = Convert.FromBase64String(p[2]);
                var expected = Convert.FromBase64String(p[3]);
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch { return false; }
        }
        // Backward compatibility with databases created by the earlier SHA-256 version.
        using var sha = SHA256.Create();
        var legacy = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes("CoachPulseAI_Salt_" + password)));
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(legacy), Encoding.UTF8.GetBytes(stored));
    }
}
