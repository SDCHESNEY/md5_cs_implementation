using System.Text;

namespace Md5.Core;

public sealed class Md5Hasher : IMd5Hasher
{
    public byte[] ComputeHash(byte[] input)
    {
        ArgumentNullException.ThrowIfNull(input);

        using var stream = new MemoryStream(input, writable: false);
        return ComputeHash(stream);
    }

    public byte[] ComputeHash(Stream input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var accumulator = new Md5Accumulator();
        var buffer = new byte[4096];
        int bytesRead;

        while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            accumulator.Update(buffer.AsSpan(0, bytesRead));
        }

        return accumulator.FinalizeHash();
    }

    public byte[] ComputeHashFromText(string text, Encoding? encoding = null)
    {
        ArgumentNullException.ThrowIfNull(text);

        var resolvedEncoding = encoding ?? Encoding.UTF8;
        return ComputeHash(resolvedEncoding.GetBytes(text));
    }

    public byte[] ComputeHashFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return ComputeHash(stream);
    }

    public string ComputeHex(byte[] input)
    {
        return DigestFormatter.ToLowerHex(ComputeHash(input));
    }

    public string ComputeHex(Stream input)
    {
        return DigestFormatter.ToLowerHex(ComputeHash(input));
    }

    public string ComputeHexFromText(string text, Encoding? encoding = null)
    {
        return DigestFormatter.ToLowerHex(ComputeHashFromText(text, encoding));
    }

    public string ComputeHexFromFile(string path)
    {
        return DigestFormatter.ToLowerHex(ComputeHashFromFile(path));
    }
}