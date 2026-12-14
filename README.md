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

Extract the ZIP, then open `Checksum Checker.exe`. Drag a file onto the window. Enable the hash algorithms you want, then double-click a result to copy it. To check an expected value, copy it to the clipboard and double-click the **Verify** field.

## Build from source

On Windows, install Visual Studio with the .NET desktop development workload and the .NET 10 SDK. Open `Checksum Checker.sln` and build in Release configuration. The project publishes both x64 variants under `Checksum Checker/bin/Release`.

## License

[MIT](LICENSE)
