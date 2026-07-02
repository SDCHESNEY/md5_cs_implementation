# Project Guidelines

## Project Scope

- Build this project as a .NET 10 C# terminal application with a text-based UI.
- Implement the MD5 algorithm directly in project code; do not rely on `System.Security.Cryptography.MD5` for the production hash implementation.
- Use the built-in cryptography implementation only in tests or verification helpers when comparing expected digests.

## Architecture

- Keep the MD5 algorithm implementation separate from the TUI or console interaction layer.
- Prefer a small core library or isolated namespace for hashing logic so it can be tested without UI dependencies.
- Keep input parsing, output formatting, and screen rendering outside the hashing engine.
- Favor deterministic, side-effect-free methods in the MD5 core.

## Code Style

- Use modern C# with clear naming, small methods, and straightforward control flow.
- Prefer file-scoped namespaces and SDK-style .NET project defaults when creating project files.
- Add brief comments only where bitwise operations, padding rules, or endian conversions would otherwise be hard to follow.
- Avoid unnecessary abstraction; keep the implementation close to the MD5 algorithm steps.

## Algorithm Requirements

- Follow the MD5 specification from RFC 1321 for padding, block processing, round functions, constants, and little-endian word handling.
- Preserve the standard digest output format as lowercase hexadecimal.
- Be explicit about byte encoding for text input and default to UTF-8 unless the calling code requires something else.
- If incremental or streaming support is added, keep the API consistent with block-based processing semantics.

## Build and Test

- Use the `dotnet` CLI for restore, build, and test workflows.
- Follow the SDK pinned in `global.json` and keep solution targets aligned with `.NET 10` unless the project intentionally changes runtime support.
- Prefer these commands when the corresponding project files exist: `dotnet restore`, `dotnet build`, and `dotnet test`.
- Add tests for standard MD5 test vectors, including the empty string, short ASCII strings, long inputs, and multi-block inputs.
- When validating the custom implementation, compare known outputs against RFC test vectors before changing UI behavior.

## Conventions

- Treat correctness of the hashing algorithm as more important than UI polish.
- Keep TUI concerns isolated so the hashing engine remains reusable from tests or other entry points.
- Do not introduce external dependencies for hashing logic unless there is a clear project-level need unrelated to MD5 itself.