using System;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// 账号密码摘要工具。
/// 存档里不再保存明文：新注册账号写入 "sha256:..." 摘要；
/// 旧存档里的明文密码仍可登录，登录成功后自动升级为摘要。
/// </summary>
public static class PasswordUtil
{
    private const string Prefix = "sha256:";

    // 固定盐只适用于本地 Demo；正式项目应改为「每账号随机盐 + 服务端校验」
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

    /// <summary>校验明文密码；兼容旧存档里的明文。</summary>
    public static bool Verify(string raw, string stored)
    {
        if (string.IsNullOrEmpty(stored)) return false;

        if (IsHashed(stored))
            return string.Equals(Hash(raw), stored, StringComparison.Ordinal);

        return string.Equals(raw, stored, StringComparison.Ordinal);
    }
}
