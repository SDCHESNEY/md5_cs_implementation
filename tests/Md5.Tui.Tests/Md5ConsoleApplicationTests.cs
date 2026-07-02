using System.Security.Cryptography;
using System.Text;
using Md5.Core;
using Md5.Tui;

namespace Md5.Tui.Tests;

public sealed class Md5ConsoleApplicationTests
{
    [Fact]
    public void Run_TextFlow_ShowsExpectedDigest()
    {
        var console = new FakeConsole("1", "abc", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Input type : Text", output);
        Assert.Contains("MD5        : 900150983cd24fb0d6963f7d28e17f72", output);
        Assert.Contains("Encoding   : UTF-8", output);
    }

    [Fact]
    public void Run_FileFlow_ShowsDigestAndPathMetadata()
    {
        var filePath = Path.GetTempFileName();

        try
        {
            File.WriteAllText(filePath, "file flow");
            var console = new FakeConsole("2", filePath, string.Empty, "7");
            var application = new Md5ConsoleApplication(new Md5Hasher(), console);

            application.Run();

            var output = console.GetOutput();
            Assert.Contains("Input type : File", output);
            Assert.Contains(filePath, output);
            Assert.Contains("Mode       : Streamed file read", output);
            Assert.Contains("MD5        : " + Convert.ToHexStringLower(MD5.HashData(Encoding.UTF8.GetBytes("file flow"))), output);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void Run_FileFlow_QuotedPathWithEscapedSpaces_IsNormalizedAndHashed()
    {
        var directoryPath = Path.Combine(Path.GetTempPath(), "md5 tui spaced path");
        Directory.CreateDirectory(directoryPath);
        var filePath = Path.Combine(directoryPath, "quoted file.txt");

        try
        {
            File.WriteAllText(filePath, "quoted path content");
            var pastedPath = '"' + filePath.Replace(" ", "\\ ", StringComparison.Ordinal) + '"';
            var console = new FakeConsole("2", pastedPath, string.Empty, "7");
            var application = new Md5ConsoleApplication(new Md5Hasher(), console);

            application.Run();

            var output = console.GetOutput();
            Assert.Contains("Input type : File", output);
            Assert.Contains(filePath, output);
            Assert.Contains("MD5        : " + Convert.ToHexStringLower(MD5.HashData(Encoding.UTF8.GetBytes("quoted path content"))), output);
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath);
            }
        }
    }

    [Fact]
    public void Run_FileFlow_MissingFileShowsReadableError()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.bin");
        var console = new FakeConsole("2", missingPath, string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        Assert.Contains("Error: The specified directory does not exist.", console.GetOutput());
    }

    [Fact]
    public void Run_HexFlow_ShowsExpectedDigestAndMetadata()
    {
        var console = new FakeConsole("3", "48 65 6c 6c 6f", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Input type : Binary (hex)", output);
        Assert.Contains("MD5        : 8b1a9953c4611296a827abf8c47804d7", output);
        Assert.Contains("Encoding   : Hexadecimal", output);
    }

    [Fact]
    public void Run_HexFlow_InvalidHexShowsValidationError()
    {
        var console = new FakeConsole("3", "abc", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        Assert.Contains("Error: Hex input must contain an even number of digits.", console.GetOutput());
    }

    [Fact]
    public void Run_Base64Flow_ShowsExpectedDigest()
    {
        var console = new FakeConsole("4", "SGVsbG8=", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Input type : Binary (Base64)", output);
        Assert.Contains("MD5        : 8b1a9953c4611296a827abf8c47804d7", output);
        Assert.Contains("Encoding   : Base64", output);
    }

    [Fact]
    public void Run_Base64Flow_InvalidInputShowsValidationError()
    {
        var console = new FakeConsole("4", "@@not-base64@@", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        Assert.Contains("Error: Base64 input is not valid.", console.GetOutput());
    }

    [Fact]
    public void Run_VerificationFlow_ShowsMismatch()
    {
        var console = new FakeConsole("5", "1", "abc", "ffffffffffffffffffffffffffffffff", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Expected   : ffffffffffffffffffffffffffffffff", output);
        Assert.Contains("Status     : MISMATCH", output);
    }

    [Fact]
    public void Run_VerificationFlow_ShowsMatch()
    {
        var console = new FakeConsole("5", "4", "SGVsbG8=", "8B1A9953C4611296A827ABF8C47804D7", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Expected   : 8b1a9953c4611296a827abf8c47804d7", output);
        Assert.Contains("Status     : MATCH", output);
    }

    [Theory]
    [InlineData("too-short", "Expected MD5 digest must be exactly 32 hexadecimal characters.")]
    [InlineData("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz", "Expected MD5 digest must contain only hexadecimal characters.")]
    public void Run_VerificationFlow_InvalidExpectedDigestShowsValidationError(string expectedDigest, string expectedError)
    {
        var console = new FakeConsole("5", "1", "abc", expectedDigest, string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        Assert.Contains("Error: " + expectedError, console.GetOutput());
    }

    [Fact]
    public void Run_HelpFlow_ShowsMd5Guidance()
    {
        var console = new FakeConsole("6", string.Empty, "7");
        var application = new Md5ConsoleApplication(new Md5Hasher(), console);

        application.Run();

        var output = console.GetOutput();
        Assert.Contains("Help / About MD5", output);
        Assert.Contains("MD5 is not suitable for modern cryptographic security", output);
    }

    private sealed class FakeConsole(params string[] inputs) : IConsoleAdapter
    {
        private readonly Queue<string> _inputs = new(inputs);
        private readonly StringBuilder _output = new();

        public void Clear()
        {
        }

        public string? ReadLine()
        {
            return _inputs.Count > 0 ? _inputs.Dequeue() : null;
        }

        public void Write(string value)
        {
            _output.Append(value);
        }

        public void WriteLine(string value = "")
        {
            _output.AppendLine(value);
        }

        public string GetOutput()
        {
            return _output.ToString();
        }
    }
}