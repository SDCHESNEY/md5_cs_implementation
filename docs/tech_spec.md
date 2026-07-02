# Technical Specification: TUI-Based .NET MD5 Application

## 1. Overview

This document defines the technical specification and phased implementation plan for a .NET-based terminal user interface (TUI) application that implements the MD5 hashing algorithm directly in C# code. The application must allow a user to generate MD5 hashes for multiple input types, including plain text, files, and binary content, while keeping the hashing engine independent from the TUI layer.

The primary objective is to build a correct, testable, and reusable MD5 implementation first, then expose it through a TUI workflow that supports common hashing tasks and verification scenarios.

## 2. Goals

- Implement MD5 directly in project code according to RFC 1321.
- Provide a TUI workflow for hashing text, files, and binary input.
- Support hashing of large files without loading the entire file into memory.
- Keep the hashing engine reusable outside the TUI.
- Provide deterministic and well-tested output using standard MD5 lowercase hexadecimal formatting.
- Enable verification against known MD5 values.

## 3. Non-Goals

- Building a cryptographically secure hashing product for modern security use cases.
- Replacing stronger algorithms such as SHA-256 for security-sensitive workflows.
- Implementing a GUI desktop application.
- Adding network-based hashing services in the initial release.
- Optimizing beyond what is needed for correctness, maintainability, and reasonable file-processing performance.

## 4. Intended Users and Use Cases

### 4.1 Intended Users

- Developers learning how MD5 works internally.
- Users who need to calculate or verify MD5 hashes from a terminal.
- Testers validating file integrity in local workflows.

### 4.2 Primary Use Cases

- Hash a text string entered interactively.
- Hash the contents of a file from a selected path.
- Hash binary content supplied as hexadecimal or Base64 input.
- Verify whether a given input matches an expected MD5 digest.
- Display digest results in a clear TUI output view.

## 5. Functional Requirements

### 5.1 Input Modes

The application must support the following input modes:

1. Text input
2. File input
3. Binary input from hexadecimal text
4. Binary input from Base64 text
5. Optional direct path entry or drag-paste path entry in terminal environments where that is practical

### 5.2 Hash Output

For every supported input mode, the application must:

- Produce a 128-bit MD5 digest.
- Render the digest as a 32-character lowercase hexadecimal string.
- Show enough metadata to identify what was hashed, such as input type and file path when applicable.

### 5.3 Verification Mode

The application should support a verification flow where the user:

1. Selects an input source.
2. Provides an expected MD5 hash.
3. Receives a pass or fail result.

Verification mode must normalize the expected digest by trimming whitespace and accepting uppercase or lowercase hex input before comparison.

### 5.4 File Handling

For file-based hashing, the application must:

- Read files as binary streams.
- Process files incrementally in blocks.
- Avoid loading the full file into memory.
- Detect and report missing files, permission issues, and read failures.

### 5.5 Binary Input Handling

For binary content, the application must:

- Accept hexadecimal input with or without spaces.
- Accept Base64 input.
- Validate malformed hex or Base64 and return user-facing errors.

### 5.6 TUI Navigation

The TUI must support:

- A main menu with clear choices.
- A dedicated flow for each hashing mode.
- A result view that shows the digest and relevant metadata.
- An option to return to the main menu after each completed task.
- An option to exit cleanly.

## 6. Quality Requirements

### 6.1 Correctness

- The MD5 engine must match RFC 1321 behavior.
- Known test vectors must pass exactly.
- Multi-block messages must produce correct output.

### 6.2 Maintainability

- The implementation must separate hashing logic from user interaction.
- Code should be organized into clear, small components.
- Public APIs should be minimal and explicit.

### 6.3 Performance

- File hashing should use streamed reads with configurable or fixed chunk sizes.
- The implementation should avoid unnecessary allocations in inner loops where practical.
- Performance optimization must not obscure algorithm correctness.

### 6.4 Usability

- Users must be able to complete a basic hash operation without command-line arguments.
- Errors should be actionable and specific.
- Hash results should be easy to copy from terminal output.

## 7. Recommended Technical Stack

- Runtime: .NET 10 SDK
- Language: C# 12 or current stable C# supported by the selected SDK
- Application style: Console application with TUI features
- Test framework: xUnit or NUnit
- Assertion library: Built-in assertions are sufficient

### 7.1 TUI Library Choice

Preferred option:

- Spectre.Console for menus, prompts, validation messages, tables, and result panels

Fallback option:

- Plain `System.Console` if the project must avoid third-party UI dependencies

Rationale:

- A TUI library reduces boilerplate for menus and validation while preserving terminal-based execution.
- The hashing engine remains independent of the UI dependency.

## 8. High-Level Architecture

The solution should be split into logical layers.

### 8.1 Proposed Projects

1. `src/Md5.Core`
2. `src/Md5.Tui`
3. `tests/Md5.Core.Tests`
4. `tests/Md5.Tui.Tests` (optional in the first phase)

### 8.2 Layer Responsibilities

#### Md5.Core

- Implements RFC 1321 MD5 processing.
- Exposes APIs for hashing byte arrays, strings, streams, and files.
- Contains input normalization helpers for hex and Base64 if these are considered reusable.
- Contains no UI dependencies.

#### Md5.Tui

- Presents menus and prompts.
- Validates user input before calling the core API.
- Converts textual binary representations into bytes.
- Displays results and verification status.

#### Test Projects

- Validate correctness, boundary conditions, input parsing, and error handling.

## 9. Detailed Design

### 9.1 Core MD5 Engine

The MD5 engine must implement:

1. Initialization of the four 32-bit state words: A, B, C, D.
2. Message padding with a `1` bit followed by `0` bits.
3. Appending the original message length as a 64-bit little-endian value.
4. Processing input in 512-bit (64-byte) blocks.
5. Four rounds of 16 operations using the MD5 auxiliary functions.
6. Final digest assembly in little-endian byte order.

### 9.2 Internal Components

Suggested core types:

- `Md5Hasher`
- `Md5State`
- `Md5Constants`
- `Md5Padding`
- `DigestFormatter`
- `BinaryInputParser`

These names are suggestions, not mandatory public API requirements.

### 9.3 Public Core API

Suggested minimum API surface:

```csharp
public interface IMd5Hasher
{
    byte[] ComputeHash(byte[] input);
    byte[] ComputeHash(Stream input);
    byte[] ComputeHashFromText(string text, Encoding? encoding = null);
    byte[] ComputeHashFromFile(string path);
    string ComputeHex(byte[] input);
    string ComputeHex(Stream input);
    string ComputeHexFromText(string text, Encoding? encoding = null);
    string ComputeHexFromFile(string path);
}
```

Alternative approach:

- Use a concrete `Md5Hasher` class instead of an interface if the project prefers simpler design.

### 9.4 Binary Input Parsing

Suggested parsing rules:

- Hex mode accepts `0-9`, `a-f`, `A-F`, and optional whitespace.
- Hex mode rejects odd-length content after whitespace removal.
- Base64 mode rejects malformed input with a descriptive validation error.

### 9.5 File Hashing Behavior

Suggested file hashing behavior:

- Use `FileStream` opened for read-only binary access.
- Read blocks such as 4 KB, 8 KB, or 16 KB.
- Feed blocks into a streaming-compatible MD5 processing path.

### 9.6 Error Model

The application should distinguish between:

- User input errors
- File system errors
- Internal algorithm errors

Suggested handling:

- User input errors return validation messages in the TUI.
- File errors show a readable message and allow retry.
- Internal errors fail fast and are logged or surfaced clearly in development.

## 10. TUI Specification

### 10.1 Main Menu

The main menu should provide these actions:

1. Hash text
2. Hash file
3. Hash binary from hex
4. Hash binary from Base64
5. Verify expected MD5
6. Help / about MD5
7. Exit

### 10.2 Text Hash Flow

1. Prompt for text input.
2. Optionally allow encoding selection in a later phase.
3. Compute hash.
4. Display lowercase hex digest.
5. Offer return to menu.

### 10.3 File Hash Flow

1. Prompt for file path.
2. Validate existence and readability.
3. Stream the file into the hash engine.
4. Display digest and file metadata such as path and byte size when available.
5. Offer return to menu.

### 10.4 Binary Hash Flow

1. Prompt for input encoding type: hex or Base64.
2. Prompt for encoded binary content.
3. Parse to byte array.
4. Compute hash.
5. Display digest and byte length.

### 10.5 Verification Flow

1. Choose one of the supported input types.
2. Compute the actual digest.
3. Prompt for expected digest.
4. Compare normalized values.
5. Display `MATCH` or `MISMATCH` with both values.

Implemented behavior:

- Expected digests are trimmed, normalized to lowercase, and validated for 32-character hexadecimal format before comparison.
- Invalid expected digest input returns a user-facing validation message and returns the user to a recoverable menu state.

### 10.6 Result Presentation

The result screen should show:

- Operation type
- Input summary
- Digest
- Verification status when relevant
- Any parsing details helpful to the user

Implemented behavior:

- Text results include explicit UTF-8 metadata.
- File results include streamed-read metadata and file name context.
- Binary results include input encoding and parsing details.

### 10.7 Help / About Flow

The TUI includes a help/about screen that should:

1. Explain that MD5 produces a 128-bit digest shown as lowercase hexadecimal.
2. Summarize the supported input types.
3. Note that file hashing is streamed.
4. Clearly state that MD5 is not suitable for modern cryptographic security use cases.
5. Return the user to the main menu after acknowledgement.

## 11. Data and Control Flow

### 11.1 Text Input Flow

User input -> TUI validation -> UTF-8 bytes -> MD5 core -> hex formatting -> TUI result view

### 11.2 File Input Flow

File path -> TUI validation -> file stream -> block processor -> MD5 core finalization -> hex formatting -> TUI result view

### 11.3 Binary Input Flow

Encoded binary input -> parser -> byte array -> MD5 core -> hex formatting -> TUI result view

## 12. Security and Risk Notes

- MD5 is insecure for cryptographic security, collision resistance, and signature use cases.
- The application should clearly document that this tool is for educational, compatibility, checksum, or legacy interoperability scenarios.
- File path handling must avoid writing to user files.
- No external data transmission is required.

## 13. Observability and Diagnostics

Initial implementation can keep diagnostics minimal.

Recommended diagnostics:

- Clear exception messages in development builds
- Optional verbose mode in a later phase
- Test outputs that show expected versus actual digests on failure

## 14. Phased Implementation Plan

### Phase 1: Solution Setup and Skeleton

Deliverables:

- Create the .NET solution and project structure.
- Add the core project, TUI project, and test project.
- Wire project references and baseline build/test commands.
- Add initial README or docs references if needed.

Exit Criteria:

- `dotnet build` succeeds.
- Test project runs with placeholder tests.
- TUI project launches to a placeholder main menu.

### Phase 2: Core MD5 Engine

Deliverables:

- Implement RFC 1321 state initialization.
- Implement padding and length encoding.
- Implement 64-step block transformation logic.
- Implement digest byte output and lowercase hex formatting.
- Expose byte-array and text hashing APIs.

Exit Criteria:

- RFC standard MD5 test vectors pass.
- Empty input and multi-block input tests pass.
- Core code has no UI dependencies.

### Phase 3: Streaming and File Hashing

Deliverables:

- Add stream-based hashing support.
- Add file-based hashing support.
- Ensure large files are processed incrementally.
- Add file error handling.

Exit Criteria:

- File hashing tests pass on small and large sample files.
- Hashing a file does not require full in-memory loading.
- File not found and permission failure cases are handled cleanly.

### Phase 4: Binary Parsing Support

Deliverables:

- Add hex-to-bytes parser.
- Add Base64-to-bytes parser.
- Add validation and user-facing error messages.

Exit Criteria:

- Valid hex and Base64 inputs hash correctly.
- Malformed hex and Base64 inputs fail with clear messages.

### Phase 5: TUI Workflow Implementation

Deliverables:

- Implement the main menu.
- Implement text, file, and binary hash flows.
- Implement the verification flow.
- Implement result and error views.

Exit Criteria:

- A user can complete each supported workflow from the terminal.
- Errors return the user to a recoverable state.
- Output is consistent and readable.

### Phase 6: Hardening and Documentation

Deliverables:

- Improve input validation and messages.
- Add help/about content for MD5 limitations.
- Review code structure and remove unnecessary complexity.
- Finalize technical documentation and examples.

Exit Criteria:

- Tests pass.
- Acceptance criteria are satisfied.
- Documentation reflects delivered behavior.

## 15. Testing Strategy

### 15.1 Unit Tests for MD5 Core

The core test suite must cover:

- RFC 1321 canonical test vectors
- Empty input
- Single-byte input
- Inputs shorter than one block
- Inputs exactly one block long
- Inputs longer than one block
- Repeated hashing consistency
- Lowercase hex formatting

Suggested RFC vectors:

- `""` -> `d41d8cd98f00b204e9800998ecf8427e`
- `"a"` -> `0cc175b9c0f1b6a831c399e269772661`
- `"abc"` -> `900150983cd24fb0d6963f7d28e17f72`
- `"message digest"` -> `f96b697d7cb7938d525a2f31aaf161d0`
- `"abcdefghijklmnopqrstuvwxyz"` -> `c3fcd3d76192e4007dfb496cca67e13b`
- `"ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"` -> `d174ab98d277d9f5a5611c2c9f419d9f`
- `"12345678901234567890123456789012345678901234567890123456789012345678901234567890"` -> `57edf4a22be3c955ac49da2e2107b67a`

### 15.2 Stream and File Tests

The test suite must cover:

- Hashing a file with known content
- Hashing binary files
- Hashing large files spanning many blocks
- File not found behavior
- Permission or read-failure behavior where practical in the local test environment

### 15.3 Binary Parser Tests

The test suite must cover:

- Valid hex with no spaces
- Valid hex with spaces
- Invalid hex characters
- Odd-length hex input
- Valid Base64 input
- Invalid Base64 input

### 15.4 TUI-Level Tests

Depending on the chosen UI implementation, tests may include:

- Menu selection flow tests
- Input validation behavior
- Verification result formatting

If full TUI automation is expensive early on, prioritize:

- core correctness tests
- parsing tests
- thin UI orchestration tests where feasible

Current automated coverage includes:

- text hashing flow
- file hashing flow
- quoted and escaped-space file path normalization
- missing-file or missing-directory error handling
- valid and invalid hex input flows
- valid and invalid Base64 input flows
- verification match and mismatch flows
- invalid expected-digest validation
- help/about screen rendering

### 15.5 Cross-Verification Tests

For tests only, compare the custom implementation against `System.Security.Cryptography.MD5` over a representative set of generated inputs to detect algorithmic drift.

This is a verification aid, not a production dependency.

## 16. Acceptance Criteria

### 16.1 Functional Acceptance Criteria

- The application can hash a user-entered text string and display the correct MD5 hex digest.
- The application can hash a file by path and display the correct MD5 hex digest.
- The application can hash binary input provided as hex text.
- The application can hash binary input provided as Base64 text.
- The application can verify an expected MD5 value and report match or mismatch.

### 16.2 Technical Acceptance Criteria

- The production hashing path does not call `System.Security.Cryptography.MD5`.
- The core MD5 logic is isolated from the TUI layer.
- File hashing uses streamed reads rather than full-file buffering.
- Digest output is always lowercase hexadecimal.
- The solution builds and tests successfully through the `dotnet` CLI.

### 16.3 Testing Acceptance Criteria

- All RFC 1321 test vectors pass.
- Unit tests cover text, stream, file, and binary parsing scenarios.
- Failure paths for invalid input are tested.
- At least one multi-block file hashing case is tested.

### 16.4 User Experience Acceptance Criteria

- A user can reach each supported operation from a visible main menu.
- Error messages explain what input was invalid and how to correct it.
- After each operation, the user can return to the main menu without restarting the application.

## 17. Open Design Decisions

The following decisions should be confirmed during implementation:

- Whether to use Spectre.Console or plain `System.Console` for the TUI
- Whether text encoding selection is required in the first release or deferred
- Whether verification mode should be a separate menu item or integrated into each hash flow
- Whether the core API should expose incremental update/finalize primitives publicly or keep them internal

## 18. Suggested Delivery Order

Recommended execution order:

1. Create the solution structure.
2. Implement and test the core MD5 engine.
3. Add stream and file hashing.
4. Add binary parsing.
5. Build the TUI flows.
6. Harden validation and documentation.

This order keeps the highest-risk correctness work in the earliest phases and reduces the chance of coupling the UI to unfinished hashing logic.