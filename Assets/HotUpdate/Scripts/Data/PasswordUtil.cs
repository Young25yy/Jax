using System;
using System.Security.Cryptography;
using System.Text;
public static class PasswordUtil
{
    private const string Prefix = "sha256:";
    private const string Salt = "JaxDemo2026";
    public static bool IsHashed(string stored)
    {
        return string.IsNullOrEmpty(stored) == false && stored.StartsWith(Prefix, StringComparison.Ordinal);
    }
    public static string Hash(string raw)
    {
        if (raw == null) raw = string.Empty;
        byte[] bytes;
        using (var sha = SHA256.Create())
        {
            bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(Salt + raw));
        }
        var builder = new StringBuilder(Prefix.Length + bytes.Length * 2);
        builder.Append(Prefix);
        foreach (var b in bytes)
            builder.Append(b.ToString("x2"));
        return builder.ToString();
    }
        public static bool Verify(string raw, string stored)
    {
        if (string.IsNullOrEmpty(stored)) return false;
        if (IsHashed(stored))
            return string.Equals(Hash(raw), stored, StringComparison.Ordinal);
        return string.Equals(raw, stored, StringComparison.Ordinal);
    }
}
