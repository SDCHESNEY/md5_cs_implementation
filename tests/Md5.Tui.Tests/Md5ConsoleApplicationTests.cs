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
            Assert.Contains("MD5        : " + Convert.ToHexStringLower(MD5.HashData(Encoding.UTF8.GetBytes("file flow"))), output);
        }
        finally
        {
            File.Delete(filePath);
        }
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