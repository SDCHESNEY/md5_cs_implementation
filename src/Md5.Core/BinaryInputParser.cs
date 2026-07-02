namespace Md5.Core;

public static class BinaryInputParser
{
    public static bool TryParseHex(string? input, out byte[] bytes, out string? error)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            bytes = Array.Empty<byte>();
            error = "Hex input cannot be empty.";
            return false;
        }

        var sanitized = new string(input.Where(static character => !char.IsWhiteSpace(character)).ToArray());

        if (sanitized.Length == 0)
        {
            bytes = Array.Empty<byte>();
            error = "Hex input cannot be empty.";
            return false;
        }

        if (sanitized.Length % 2 != 0)
        {
            bytes = Array.Empty<byte>();
            error = "Hex input must contain an even number of digits.";
            return false;
        }

        try
        {
            bytes = Convert.FromHexString(sanitized);
            error = null;
            return true;
        }
        catch (FormatException)
        {
            bytes = Array.Empty<byte>();
            error = "Hex input contains invalid characters.";
            return false;
        }
    }

    public static bool TryParseBase64(string? input, out byte[] bytes, out string? error)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            bytes = Array.Empty<byte>();
            error = "Base64 input cannot be empty.";
            return false;
        }

        try
        {
            bytes = Convert.FromBase64String(input.Trim());
            error = null;
            return true;
        }
        catch (FormatException)
        {
            bytes = Array.Empty<byte>();
            error = "Base64 input is not valid.";
            return false;
        }
    }

    public static bool TryNormalizeDigest(string? input, out string normalizedDigest, out string? error)
    {
        normalizedDigest = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Expected MD5 digest cannot be empty.";
            return false;
        }

        var trimmed = input.Trim();

        if (trimmed.Length != 32)
        {
            error = "Expected MD5 digest must be exactly 32 hexadecimal characters.";
            return false;
        }

        if (trimmed.Any(static character => !Uri.IsHexDigit(character)))
        {
            error = "Expected MD5 digest must contain only hexadecimal characters.";
            return false;
        }

        normalizedDigest = trimmed.ToLowerInvariant();
        error = null;
        return true;
    }
}