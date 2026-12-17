using Microsoft.VisualBasic.CompilerServices;

namespace CargoHub.Security;

using System.Security.Cryptography;
using System.Text;

public static class DataEncryptor
{
    private static readonly byte[] s_encryptionKey = Convert.FromBase64String(
        Environment.GetEnvironmentVariable("DATA_ENCRYPTION_KEY")
        ?? throw new InvalidOperationException("DATA_ENCRYPTION_KEY is not made"));

    public static string Encrypt(string plainText)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = new byte[plainBytes.Length];
        var authenticationTag = new byte[16];

        using var aesGcm = new AesGcm(s_encryptionKey, 16);
        aesGcm.Encrypt(nonce, plainBytes, cipherBytes, authenticationTag);

        return Convert.ToBase64String(nonce.Concat(authenticationTag).Concat(cipherBytes).ToArray());
    }

    public static string Decrypt(string encryptedText)
    {
        var payload = Convert.FromBase64String(encryptedText);
        var nonce = payload[..12];
        var authenticationTag = payload[12..28];
        var cipherBytes = payload[28..];
        var plainBytes = new byte[cipherBytes.Length];

        using var aesGcm = new AesGcm(s_encryptionKey, 16);
        aesGcm.Decrypt(nonce, cipherBytes, authenticationTag, plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }
}

