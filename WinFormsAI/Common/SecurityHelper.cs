using System.Security.Cryptography;
using System.Text;

namespace WinFormsAI.Common;

/// <summary>
/// 安全辅助类：密码哈希、字符串加解密（AES）
/// </summary>
public static class SecurityHelper
{
    /// <summary>生成随机盐（16 字节 Base64）</summary>
    public static string GenerateSalt(int size = 16)
    {
        var bytes = new byte[size];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>使用 PBKDF2-SHA256 对密码进行哈希</summary>
    public static string HashPassword(string password, string salt, int iterations = 10000)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(
            Encoding.UTF8.GetBytes(password),
            Convert.FromBase64String(salt),
            iterations,
            HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
        return Convert.ToBase64String(hash);
    }

    /// <summary>校验密码</summary>
    public static bool VerifyPassword(string password, string salt, string expectedHash, int iterations = 10000)
    {
        string actual = HashPassword(password, salt, iterations);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(actual),
            Encoding.UTF8.GetBytes(expectedHash));
    }

    /// <summary>
    /// AES 加密字符串（用于加密配置中的连接串等敏感信息）
    /// </summary>
    public static string AesEncrypt(string plain, string key)
    {
        if (string.IsNullOrEmpty(plain)) return plain;
        using var aes = Aes.Create();
        aes.Key = DeriveKey(key, aes.KeySize / 8);
        aes.IV = new byte[16]; // 简化：固定 IV，实际生产可随机生成并保存
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var enc = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(plain);
        var cipher = enc.TransformFinalBlock(bytes, 0, bytes.Length);
        return Convert.ToBase64String(cipher);
    }

    /// <summary>AES 解密字符串</summary>
    public static string AesDecrypt(string cipherBase64, string key)
    {
        if (string.IsNullOrEmpty(cipherBase64)) return cipherBase64;
        try
        {
            using var aes = Aes.Create();
            aes.Key = DeriveKey(key, aes.KeySize / 8);
            aes.IV = new byte[16];
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var dec = aes.CreateDecryptor();
            var cipher = Convert.FromBase64String(cipherBase64);
            var bytes = dec.TransformFinalBlock(cipher, 0, cipher.Length);
            return Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return cipherBase64;
        }
    }

    private static byte[] DeriveKey(string key, int length)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(key));
        var result = new byte[length];
        Array.Copy(hash, result, Math.Min(length, hash.Length));
        return result;
    }
}
