# md5_cs_implementation

A .NET 10 solution for building a terminal-based MD5 hashing application in C#. The project is designed around a reusable MD5 core library and a separate text-based user interface so the hashing logic can be tested independently from the console workflow.

## Status

The repository is currently scaffolded and buildable. The solution structure, shared build configuration, and test project are in place, but the MD5 engine and TUI workflows have not been implemented yet.

Current state:

- Solution and projects target `.NET 10`
- `src/Md5.Core` exists as the hashing library project
- `src/Md5.Tui` exists as the terminal application project
- `tests/Md5.Core.Tests` exists as the unit test project
- The app and test code are still placeholder implementations

## Goals

- Implement MD5 directly in project code according to RFC 1321
- Support hashing text, files, and binary input
- Keep the hashing engine reusable and independent from the TUI
- Verify correctness with standard MD5 test vectors and cross-checks in tests

## Solution Architecture

The solution is organized into three primary projects:

- `src/Md5.Core`: core hashing logic, byte processing, digest formatting, and reusable parsing helpers
- `src/Md5.Tui`: terminal user interface, input collection, validation, and result presentation
- `tests/Md5.Core.Tests`: unit tests for RFC vectors, boundary cases, streaming behavior, and parsing rules

This separation keeps the MD5 implementation isolated from console concerns and makes the hashing logic easier to validate and reuse.

## Planned Functionality

The application is intended to support these workflows:

- Hash a text string entered interactively
- Hash a file from a local path using streamed reads
- Hash binary data supplied as hexadecimal text
- Hash binary data supplied as Base64 text
- Verify whether an expected MD5 value matches the computed digest

All digest output should be rendered as lowercase hexadecimal.

## Implementation Approach

The implementation follows the project specification in `docs/tech_spec.md`.

High-level delivery order:

1. Implement the RFC 1321 MD5 core in `src/Md5.Core`
2. Add stream and file hashing support
3. Add binary input parsing for hex and Base64
4. Build the TUI menu flows in `src/Md5.Tui`
5. Replace placeholder tests with RFC vectors and negative cases

## Build and Test

The repository is pinned to the `.NET 10` SDK through `global.json`.

Common commands:

```bash
dotnet restore
dotnet build md5_cs_implementation.sln
dotnet test md5_cs_implementation.sln
```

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
│   └── Md5.Core.Tests/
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