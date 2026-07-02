using System.Text;
using Md5.Core;

namespace Md5.Tui;

public sealed class Md5ConsoleApplication
{
    private readonly IConsoleAdapter _console;
    private readonly IMd5Hasher _hasher;

    public Md5ConsoleApplication(IMd5Hasher hasher, IConsoleAdapter console)
    {
        _hasher = hasher;
        _console = console;
    }

    public void Run()
    {
        while (true)
        {
            ShowMainMenu();

            switch (_console.ReadLine()?.Trim())
            {
                case "1":
                    HandleHashText();
                    break;
                case "2":
                    HandleHashFile();
                    break;
                case "3":
                    HandleHashHex();
                    break;
                case "4":
                    HandleHashBase64();
                    break;
                case "5":
                    HandleVerification();
                    break;
                case "6":
                    ShowHelp();
                    break;
                case "7":
                case "0":
                    return;
                default:
                    ShowError("Select one of the listed menu options.");
                    break;
            }
        }
    }

    private void ShowMainMenu()
    {
        _console.Clear();
        _console.WriteLine("MD5 Hash Utility");
        _console.WriteLine("================");
        _console.WriteLine("1. Hash text");
        _console.WriteLine("2. Hash file");
        _console.WriteLine("3. Hash binary from hex");
        _console.WriteLine("4. Hash binary from Base64");
        _console.WriteLine("5. Verify expected MD5");
        _console.WriteLine("6. Help / about MD5");
        _console.WriteLine("7. Exit");
        _console.WriteLine();
        _console.Write("Select an option: ");
    }

    private void HandleHashText()
    {
        _console.Clear();
        _console.WriteLine("Hash Text");
        _console.WriteLine("=========");

        var result = BuildTextResult();
        ShowResult(result);
    }

    private void HandleHashFile()
    {
        _console.Clear();
        _console.WriteLine("Hash File");
        _console.WriteLine("=========");

        var result = BuildFileResult();
        if (result is not null)
        {
            ShowResult(result);
        }
    }

    private void HandleHashHex()
    {
        _console.Clear();
        _console.WriteLine("Hash Binary From Hex");
        _console.WriteLine("====================");

        var result = BuildHexResult();
        if (result is not null)
        {
            ShowResult(result);
        }
    }

    private void HandleHashBase64()
    {
        _console.Clear();
        _console.WriteLine("Hash Binary From Base64");
        _console.WriteLine("=======================");

        var result = BuildBase64Result();
        if (result is not null)
        {
            ShowResult(result);
        }
    }

    private void HandleVerification()
    {
        _console.Clear();
        _console.WriteLine("Verify Expected MD5");
        _console.WriteLine("===================");
        _console.WriteLine("1. Verify text input");
        _console.WriteLine("2. Verify file input");
        _console.WriteLine("3. Verify hex input");
        _console.WriteLine("4. Verify Base64 input");
        _console.WriteLine();
        _console.Write("Select an input mode: ");

        HashResult? result = (_console.ReadLine()?.Trim()) switch
        {
            "1" => BuildTextResult(),
            "2" => BuildFileResult(),
            "3" => BuildHexResult(),
            "4" => BuildBase64Result(),
            _ => null
        };

        if (result is null)
        {
            ShowError("Select one of the listed verification options.");
            return;
        }

        _console.Write("Enter the expected MD5 digest: ");
        var expected = _console.ReadLine();

        if (!BinaryInputParser.TryNormalizeDigest(expected, out var normalizedDigest, out var error))
        {
            ShowError(error ?? "Expected digest is invalid.");
            return;
        }

        var isMatch = string.Equals(result.Digest, normalizedDigest, StringComparison.OrdinalIgnoreCase);
        ShowResult(result, normalizedDigest, isMatch);
    }

    private void ShowHelp()
    {
        _console.Clear();
        _console.WriteLine("Help / About MD5");
        _console.WriteLine("================");
        _console.WriteLine("MD5 produces a 128-bit digest rendered here as 32 lowercase hexadecimal characters.");
        _console.WriteLine("This tool supports hashing text, files, hexadecimal binary input, and Base64 binary input.");
        _console.WriteLine("File hashing is streamed so large files do not need to be loaded into memory all at once.");
        _console.WriteLine("MD5 is not suitable for modern cryptographic security, signatures, or password storage.");
        _console.WriteLine("Use this tool for learning, compatibility checks, and legacy checksum workflows.");
        PauseForMenu();
    }

    private HashResult BuildTextResult()
    {
        _console.Write("Enter text to hash (empty input hashes the empty string): ");
        var text = _console.ReadLine() ?? string.Empty;
        var byteCount = Encoding.UTF8.GetByteCount(text);

        return new HashResult(
            "Text",
            $"{text.Length} characters, {byteCount} UTF-8 bytes",
            _hasher.ComputeHexFromText(text),
            byteCount,
            ["Encoding   : UTF-8"]);
    }

    private HashResult? BuildFileResult()
    {
        _console.WriteLine("Tip: you can paste a file path directly from your shell when available.");
        _console.Write("Enter file path: ");
        var normalizedPath = NormalizePath(_console.ReadLine());

        if (string.IsNullOrWhiteSpace(normalizedPath))
        {
            ShowError("File path cannot be empty.");
            return null;
        }

        try
        {
            var fileInfo = new FileInfo(normalizedPath);
            return new HashResult(
                "File",
                fileInfo.FullName,
                _hasher.ComputeHexFromFile(fileInfo.FullName),
                fileInfo.Length,
                ["Mode       : Streamed file read", $"File name  : {fileInfo.Name}"]);
        }
        catch (FileNotFoundException)
        {
            ShowError("The specified file does not exist.");
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            ShowError("The specified directory does not exist.");
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            ShowError("The application does not have permission to read that file.");
            return null;
        }
        catch (IOException exception)
        {
            ShowError($"Unable to read the file: {exception.Message}");
            return null;
        }
    }

    private HashResult? BuildHexResult()
    {
        _console.Write("Enter hexadecimal input: ");
        var input = _console.ReadLine();

        if (!BinaryInputParser.TryParseHex(input, out var bytes, out var error))
        {
            ShowError(error ?? "Hex input is invalid.");
            return null;
        }

        return new HashResult(
            "Binary (hex)",
            "Parsed from hexadecimal input",
            _hasher.ComputeHex(bytes),
            bytes.LongLength,
            ["Encoding   : Hexadecimal", "Parsing    : Whitespace-tolerant"]);
    }

    private HashResult? BuildBase64Result()
    {
        _console.Write("Enter Base64 input: ");
        var input = _console.ReadLine();

        if (!BinaryInputParser.TryParseBase64(input, out var bytes, out var error))
        {
            ShowError(error ?? "Base64 input is invalid.");
            return null;
        }

        return new HashResult(
            "Binary (Base64)",
            "Parsed from Base64 input",
            _hasher.ComputeHex(bytes),
            bytes.LongLength,
            ["Encoding   : Base64", "Parsing    : Standard Base64 decode"]);
    }

    private static string NormalizePath(string? rawPath)
    {
        if (string.IsNullOrWhiteSpace(rawPath))
        {
            return string.Empty;
        }

        return rawPath.Trim().Trim('"').Replace("\\ ", " ", StringComparison.Ordinal);
    }

    private void ShowResult(HashResult result, string? expectedDigest = null, bool? isMatch = null)
    {
        _console.WriteLine();
        _console.WriteLine("Result");
        _console.WriteLine("======");
        _console.WriteLine($"Input type : {result.InputType}");
        _console.WriteLine($"Summary    : {result.Summary}");
        _console.WriteLine($"Byte count : {result.ByteLength}");
        _console.WriteLine($"MD5        : {result.Digest}");

        foreach (var detail in result.Details)
        {
            _console.WriteLine(detail);
        }

        if (expectedDigest is not null && isMatch is not null)
        {
            _console.WriteLine($"Expected   : {expectedDigest}");
            _console.WriteLine($"Status     : {(isMatch.Value ? "MATCH" : "MISMATCH")}");
        }

        PauseForMenu();
    }

    private void ShowError(string message)
    {
        _console.WriteLine();
        _console.WriteLine($"Error: {message}");
        PauseForMenu();
    }

    private void PauseForMenu()
    {
        _console.WriteLine();
        _console.Write("Press Enter to return to the main menu...");
        _console.ReadLine();
    }

    private sealed record HashResult(string InputType, string Summary, string Digest, long ByteLength, IReadOnlyList<string> Details);
}