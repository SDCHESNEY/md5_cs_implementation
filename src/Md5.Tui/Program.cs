using System.Text;
using Md5.Core;

var application = new Md5ConsoleApplication(new Md5Hasher());
application.Run();

internal sealed class Md5ConsoleApplication(IMd5Hasher hasher)
{
	private readonly IMd5Hasher _hasher = hasher;

	public void Run()
	{
		while (true)
		{
			Console.Clear();
			Console.WriteLine("MD5 Hash Utility");
			Console.WriteLine("================");
			Console.WriteLine("1. Hash text");
			Console.WriteLine("2. Hash file");
			Console.WriteLine("3. Hash binary from hex");
			Console.WriteLine("4. Hash binary from Base64");
			Console.WriteLine("5. Verify expected MD5");
			Console.WriteLine("0. Exit");
			Console.WriteLine();
			Console.Write("Select an option: ");

			switch (Console.ReadLine()?.Trim())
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
				case "0":
					return;
				default:
					ShowError("Select one of the listed menu options.");
					break;
			}
		}
	}

	private void HandleHashText()
	{
		Console.Clear();
		Console.WriteLine("Hash Text");
		Console.WriteLine("=========");
		Console.Write("Enter text to hash (empty input hashes the empty string): ");
		var text = Console.ReadLine() ?? string.Empty;

		var result = new HashResult(
			InputType: "Text",
			Summary: $"{text.Length} characters, {Encoding.UTF8.GetByteCount(text)} UTF-8 bytes",
			Digest: _hasher.ComputeHexFromText(text),
			ByteLength: Encoding.UTF8.GetByteCount(text));

		ShowResult(result);
	}

	private void HandleHashFile()
	{
		Console.Clear();
		Console.WriteLine("Hash File");
		Console.WriteLine("=========");
		Console.Write("Enter file path: ");
		var rawPath = Console.ReadLine();
		var normalizedPath = NormalizePath(rawPath);

		if (string.IsNullOrWhiteSpace(normalizedPath))
		{
			ShowError("File path cannot be empty.");
			return;
		}

		try
		{
			var fileInfo = new FileInfo(normalizedPath);
			var result = new HashResult(
				InputType: "File",
				Summary: fileInfo.FullName,
				Digest: _hasher.ComputeHexFromFile(fileInfo.FullName),
				ByteLength: fileInfo.Length);

			ShowResult(result);
		}
		catch (FileNotFoundException)
		{
			ShowError("The specified file does not exist.");
		}
		catch (DirectoryNotFoundException)
		{
			ShowError("The specified directory does not exist.");
		}
		catch (UnauthorizedAccessException)
		{
			ShowError("The application does not have permission to read that file.");
		}
		catch (IOException exception)
		{
			ShowError($"Unable to read the file: {exception.Message}");
		}
	}

	private void HandleHashHex()
	{
		Console.Clear();
		Console.WriteLine("Hash Binary From Hex");
		Console.WriteLine("====================");
		Console.Write("Enter hexadecimal input: ");
		var input = Console.ReadLine();

		if (!BinaryInputParser.TryParseHex(input, out var bytes, out var error))
		{
			ShowError(error ?? "Hex input is invalid.");
			return;
		}

		var result = new HashResult(
			InputType: "Binary (hex)",
			Summary: "Parsed from hexadecimal input",
			Digest: _hasher.ComputeHex(bytes),
			ByteLength: bytes.LongLength);

		ShowResult(result);
	}

	private void HandleHashBase64()
	{
		Console.Clear();
		Console.WriteLine("Hash Binary From Base64");
		Console.WriteLine("=======================");
		Console.Write("Enter Base64 input: ");
		var input = Console.ReadLine();

		if (!BinaryInputParser.TryParseBase64(input, out var bytes, out var error))
		{
			ShowError(error ?? "Base64 input is invalid.");
			return;
		}

		var result = new HashResult(
			InputType: "Binary (Base64)",
			Summary: "Parsed from Base64 input",
			Digest: _hasher.ComputeHex(bytes),
			ByteLength: bytes.LongLength);

		ShowResult(result);
	}

	private void HandleVerification()
	{
		Console.Clear();
		Console.WriteLine("Verify Expected MD5");
		Console.WriteLine("===================");
		Console.WriteLine("1. Verify text input");
		Console.WriteLine("2. Verify file input");
		Console.WriteLine("3. Verify hex input");
		Console.WriteLine("4. Verify Base64 input");
		Console.WriteLine();
		Console.Write("Select an input mode: ");

		HashResult? result = (Console.ReadLine()?.Trim()) switch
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

		Console.Write("Enter the expected MD5 digest: ");
		var expected = Console.ReadLine();

		if (!BinaryInputParser.TryNormalizeDigest(expected, out var normalizedDigest, out var error))
		{
			ShowError(error ?? "Expected digest is invalid.");
			return;
		}

		var isMatch = string.Equals(result.Digest, normalizedDigest, StringComparison.OrdinalIgnoreCase);
		ShowResult(result, normalizedDigest, isMatch);
	}

	private HashResult BuildTextResult()
	{
		Console.Write("Enter text to hash (empty input hashes the empty string): ");
		var text = Console.ReadLine() ?? string.Empty;
		var byteCount = Encoding.UTF8.GetByteCount(text);

		return new HashResult(
			InputType: "Text",
			Summary: $"{text.Length} characters, {byteCount} UTF-8 bytes",
			Digest: _hasher.ComputeHexFromText(text),
			ByteLength: byteCount);
	}

	private HashResult? BuildFileResult()
	{
		Console.Write("Enter file path: ");
		var rawPath = Console.ReadLine();
		var normalizedPath = NormalizePath(rawPath);

		if (string.IsNullOrWhiteSpace(normalizedPath))
		{
			ShowError("File path cannot be empty.");
			return null;
		}

		try
		{
			var fileInfo = new FileInfo(normalizedPath);
			return new HashResult(
				InputType: "File",
				Summary: fileInfo.FullName,
				Digest: _hasher.ComputeHexFromFile(fileInfo.FullName),
				ByteLength: fileInfo.Length);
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
		Console.Write("Enter hexadecimal input: ");
		var input = Console.ReadLine();

		if (!BinaryInputParser.TryParseHex(input, out var bytes, out var error))
		{
			ShowError(error ?? "Hex input is invalid.");
			return null;
		}

		return new HashResult(
			InputType: "Binary (hex)",
			Summary: "Parsed from hexadecimal input",
			Digest: _hasher.ComputeHex(bytes),
			ByteLength: bytes.LongLength);
	}

	private HashResult? BuildBase64Result()
	{
		Console.Write("Enter Base64 input: ");
		var input = Console.ReadLine();

		if (!BinaryInputParser.TryParseBase64(input, out var bytes, out var error))
		{
			ShowError(error ?? "Base64 input is invalid.");
			return null;
		}

		return new HashResult(
			InputType: "Binary (Base64)",
			Summary: "Parsed from Base64 input",
			Digest: _hasher.ComputeHex(bytes),
			ByteLength: bytes.LongLength);
	}

	private static string NormalizePath(string? rawPath)
	{
		if (string.IsNullOrWhiteSpace(rawPath))
		{
			return string.Empty;
		}

		return rawPath.Trim().Trim('"').Replace("\\ ", " ", StringComparison.Ordinal);
	}

	private static void ShowResult(HashResult result, string? expectedDigest = null, bool? isMatch = null)
	{
		Console.WriteLine();
		Console.WriteLine("Result");
		Console.WriteLine("======");
		Console.WriteLine($"Input type : {result.InputType}");
		Console.WriteLine($"Summary    : {result.Summary}");
		Console.WriteLine($"Byte count : {result.ByteLength}");
		Console.WriteLine($"MD5        : {result.Digest}");

		if (expectedDigest is not null && isMatch is not null)
		{
			Console.WriteLine($"Expected   : {expectedDigest}");
			Console.WriteLine($"Status     : {(isMatch.Value ? "MATCH" : "MISMATCH")}");
		}

		PauseForMenu();
	}

	private static void ShowError(string message)
	{
		Console.WriteLine();
		Console.WriteLine($"Error: {message}");
		PauseForMenu();
	}

	private static void PauseForMenu()
	{
		Console.WriteLine();
		Console.Write("Press Enter to return to the main menu...");
		Console.ReadLine();
	}

	private sealed record HashResult(string InputType, string Summary, string Digest, long ByteLength);
}
