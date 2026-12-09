using System;
using System.Security.Cryptography;
using System.Text;

namespace Api17Track;

/// <summary>17TRACK Webhook SHA-256 signature verification helper.</summary>
public static class WebhookVerifier
{
    /// <summary>Verify a 17TRACK webhook <c>sign</c> header against the raw UTF-8 body.</summary>
    public static bool Verify(string rawBody, string signature, string secretKey)
    {
        if (rawBody == null) return false;
        return Verify(Encoding.UTF8.GetBytes(rawBody), signature, secretKey);
    }

    /// <summary>Verify a 17TRACK webhook <c>sign</c> header against raw request bytes in constant time.</summary>
    public static bool Verify(ReadOnlySpan<byte> rawBody, string signature, string secretKey)
    {
        if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrEmpty(secretKey)) return false;
        string sig = signature.Trim().ToLowerInvariant();
        if (sig.Length != 64) return false;

        byte[] received;
        try
        {
            received = Convert.FromHexString(sig);
        }
        catch (FormatException)
        {
            return false;
        }

        byte[] suffix = Encoding.UTF8.GetBytes("/" + secretKey);
        byte[] payload = new byte[rawBody.Length + suffix.Length];
        rawBody.CopyTo(payload);
        suffix.CopyTo(payload.AsSpan(rawBody.Length));
        byte[] expected = SHA256.HashData(payload);
        return CryptographicOperations.FixedTimeEquals(expected, received);
    }
}
