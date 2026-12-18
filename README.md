![GitHub Release Downloads](https://img.shields.io/github/downloads/JDawgTechie/Checksum-Checker/total?color=a855f7&labelColor=1e293b)

# Checksum Checker

Checksum Checker is a Windows app for calculating and verifying file checksums. It supports CRC32, MD5, SHA-1, SHA-256, SHA-384, and SHA-512.

![Checksum Checker showing six file hashes and a matching SHA-256 result highlighted in green](docs/images/checksum-checker.png)

*Checksum Checker verifying the SHA-256 of its own release ZIP.*

## Download

Both Windows x64 builds are available on the [Releases page](https://github.com/JDawgTechie/Checksum-Checker/releases/latest).

| Build | Runtime |
| --- | --- |
| Self-contained | Includes .NET. No separate runtime installation is needed. |
| Requires .NET 10 | Smaller download. Requires the [.NET 10 Windows Desktop Runtime for x64](https://dotnet.microsoft.com/download/dotnet/10.0). |

Extract the ZIP, then open `Checksum Checker.exe`.

## Usage

1. Drag and drop one file onto the window. Checksum Checker calculates values for the enabled algorithms.
2. Double-click a checksum result to copy its value. Double-click the **File Name** field to copy the file path.
3. To verify a file, copy the expected checksum from its source, such as the publisher's release page or checksum file.
4. Double-click the **Verify** field to paste and compare it. A matching result and the **Verify** field turn green.

## Requirements

### Requirements to run the application

- A 64-bit Windows PC running a [version of Windows supported by .NET 10](https://learn.microsoft.com/en-us/dotnet/core/install/windows#supported-versions).
- For the **Requires .NET 10** build, install the [Microsoft .NET 10 Windows Desktop Runtime for x64](https://dotnet.microsoft.com/download/dotnet/10.0). The **Self-contained** build includes the runtime.

### Requirements to build the application

- Windows with [Visual Studio 2026](https://visualstudio.microsoft.com/) and the **.NET desktop development** workload.
- The [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

## Build from source

On Windows, install Visual Studio with the .NET desktop development workload and the .NET 10 SDK. Open `Checksum Checker.sln` and build in Release configuration. The project publishes both x64 variants under `Checksum Checker/bin/Release`.

## Licenses

[MIT](LICENSE)
