# md5_cs_implementation

A .NET 10 solution for building a terminal-based MD5 hashing application in C#. The project is designed around a reusable MD5 core library and a separate text-based user interface so the hashing logic can be tested independently from the console workflow.

## Status

The repository now has a working MD5 core, an interactive console application, and automated tests for both the core hashing behavior and the primary TUI flows.

Current state:

- Solution and projects target `.NET 10`
- `src/Md5.Core` contains the MD5 engine, padding, state, digest formatting, and parsing helpers
- `src/Md5.Tui` contains the interactive console application and console adapter abstraction
- `tests/Md5.Core.Tests` covers RFC vectors, streaming, file hashing, and parsing behavior
- `tests/Md5.Tui.Tests` covers text, file, hex, Base64, verification, help, validation, and pasted-path normalization flows
- The repository currently has `27` passing automated tests across the full solution

## Goals

- Implement MD5 directly in project code according to RFC 1321
- Support hashing text, files, and binary input
- Keep the hashing engine reusable and independent from the TUI
- Verify correctness with standard MD5 test vectors and cross-checks in tests

## Solution Architecture

The solution is organized into three primary projects:

- `src/Md5.Core`: core hashing logic, byte processing, digest formatting, padding, state handling, and reusable parsing helpers
- `src/Md5.Tui`: terminal user interface, input collection, validation, result presentation, and help/about content
- `tests/Md5.Core.Tests`: unit tests for RFC vectors, boundary cases, streaming behavior, and parsing rules
- `tests/Md5.Tui.Tests`: automated menu-flow tests using a fake console adapter

This separation keeps the MD5 implementation isolated from console concerns and makes the hashing logic easier to validate and reuse.

Notable internal core types:

- `Md5Hasher`: public entrypoint for byte, stream, text, and file hashing
- `Md5State`: 32-bit MD5 working state and per-block round processing
- `Md5Padding`: RFC 1321 final block padding logic
- `DigestFormatter`: lowercase hexadecimal and digest byte formatting
- `Md5Accumulator`: streaming block accumulation and finalization

## Planned Functionality

The application is intended to support these workflows:

- Hash a text string entered interactively
- Hash a file from a local path using streamed reads
- Hash binary data supplied as hexadecimal text
- Hash binary data supplied as Base64 text
- Verify whether an expected MD5 value matches the computed digest
- Show help/about guidance describing MD5 limitations and intended usage

All digest output should be rendered as lowercase hexadecimal.

## Implementation Approach

The implementation follows the project specification in `docs/tech_spec.md`.

High-level delivery order:

1. Implement the RFC 1321 MD5 core in `src/Md5.Core`
2. Add stream and file hashing support
3. Add binary input parsing for hex and Base64
4. Build the TUI menu flows in `src/Md5.Tui`
5. Add automated coverage for both the core library and the TUI workflows

Completed implementation highlights:

- Streamed file hashing without full-file buffering
- Verification mode with normalized digest comparison
- Metadata-rich result views for text, file, hex, and Base64 inputs
- Console help/about flow that documents MD5 limitations
- Pasted file-path normalization for quoted paths and escaped spaces
- TUI validation for malformed expected digests before comparison

Current automated coverage includes:

- RFC 1321 MD5 vectors and multi-block hashing
- Stream and file hashing behavior
- Hex and Base64 parsing success and failure cases
- Verification match, mismatch, and invalid-expected-digest handling
- File-path normalization for quoted and escaped-space pasted paths
- Help/about flow rendering and user guidance

## Build and Test

The repository is pinned to the `.NET 10` SDK through `global.json`.

Common commands:

```bash
dotnet restore
dotnet build md5_cs_implementation.sln
dotnet test md5_cs_implementation.sln
```

## How to Run

To launch the terminal application from the repository root:

```bash
dotnet run --project src/Md5.Tui/Md5.Tui.csproj
```

If you want to build first and then run without rebuilding each time:

```bash
dotnet build md5_cs_implementation.sln
dotnet run --project src/Md5.Tui/Md5.Tui.csproj --no-build
```

When the application starts, the main menu lets you:

- hash text input
- hash a file path
- hash binary input from hex
- hash binary input from Base64
- verify an expected MD5 digest
- view help/about MD5 guidance

For file hashing, you can paste a normal path, a quoted path, or a shell-pasted path with escaped spaces.

## Repository Layout

```text
.
├── .github/
│   └── copilot-instructions.md
├── docs/
│   └── tech_spec.md
├── src/
│   ├── Md5.Core/
│   └── Md5.Tui/
├── tests/
│   ├── Md5.Core.Tests/
│   └── Md5.Tui.Tests/
├── Directory.Build.props
├── global.json
└── md5_cs_implementation.sln
```

## Design Constraints

- Do not use `System.Security.Cryptography.MD5` in production hashing code
- Keep the TUI layer separate from the hashing engine
- Prefer deterministic, side-effect-free core methods
- Treat correctness and test coverage as more important than UI polish

## Reference Documentation

- Project specification: `docs/tech_spec.md`
- Workspace guidance for Copilot: `.github/copilot-instructions.md`