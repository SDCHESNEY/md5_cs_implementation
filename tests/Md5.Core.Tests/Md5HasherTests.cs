using System.Security.Cryptography;
using System.Text;
using Md5.Core;

namespace Md5.Core.Tests;

public sealed class Md5HasherTests
{
    private readonly Md5Hasher _hasher = new();

    [Theory]
    [InlineData("", "d41d8cd98f00b204e9800998ecf8427e")]
    [InlineData("a", "0cc175b9c0f1b6a831c399e269772661")]
    [InlineData("abc", "900150983cd24fb0d6963f7d28e17f72")]
    [InlineData("message digest", "f96b697d7cb7938d525a2f31aaf161d0")]
    [InlineData("abcdefghijklmnopqrstuvwxyz", "c3fcd3d76192e4007dfb496cca67e13b")]
    [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", "d174ab98d277d9f5a5611c2c9f419d9f")]
    [InlineData("12345678901234567890123456789012345678901234567890123456789012345678901234567890", "57edf4a22be3c955ac49da2e2107b67a")]
    public void ComputeHexFromText_MatchesRfcVectors(string input, string expectedDigest)
    {
        var actualDigest = _hasher.ComputeHexFromText(input);

        Assert.Equal(expectedDigest, actualDigest);
    }

    [Fact]
    public void ComputeHex_StreamHashMatchesBuiltInImplementation_ForMultiBlockInput()
    {
        var bytes = Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat("multi-block-input-", 512)));
        using var stream = new MemoryStream(bytes, writable: false);

        var customDigest = _hasher.ComputeHex(stream);
        var builtInDigest = Convert.ToHexStringLower(MD5.HashData(bytes));

        Assert.Equal(builtInDigest, customDigest);
    }

    [Fact]
    public void ComputeHexFromFile_HashesFileContentUsingStreamingReads()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            var content = Encoding.UTF8.GetBytes("file hashing content");
            File.WriteAllBytes(filePath, content);

            var digest = _hasher.ComputeHexFromFile(filePath);

            Assert.Equal(Convert.ToHexStringLower(MD5.HashData(content)), digest);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void TryParseHex_AcceptsWhitespaceSeparatedHex()
    {
        var success = BinaryInputParser.TryParseHex("48 65 6c 6c 6f", out var bytes, out var error);

        Assert.True(success);
        Assert.Null(error);
        Assert.Equal("Hello", Encoding.ASCII.GetString(bytes));
    }

    [Fact]
    public void TryParseHex_RejectsOddLengthInput()
    {
        var success = BinaryInputParser.TryParseHex("abc", out _, out var error);

        Assert.False(success);
        Assert.Equal("Hex input must contain an even number of digits.", error);
    }

    [Fact]
    public void TryParseBase64_DecodesValidInput()
    {
        var success = BinaryInputParser.TryParseBase64("SGVsbG8=", out var bytes, out var error);

        Assert.True(success);
        Assert.Null(error);
        Assert.Equal("Hello", Encoding.ASCII.GetString(bytes));
    }

    [Fact]
    public void TryParseBase64_RejectsMalformedInput()
    {
        var success = BinaryInputParser.TryParseBase64("@@not-base64@@", out _, out var error);

        Assert.False(success);
        Assert.Equal("Base64 input is not valid.", error);
    }

    [Fact]
    public void TryNormalizeDigest_TrimsAndLowercasesExpectedDigest()
    {
        var success = BinaryInputParser.TryNormalizeDigest(" 900150983CD24FB0D6963F7D28E17F72 ", out var digest, out var error);

        Assert.True(success);
        Assert.Null(error);
        Assert.Equal("900150983cd24fb0d6963f7d28e17f72", digest);
    }
}