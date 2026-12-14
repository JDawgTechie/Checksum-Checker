# Checksum Checker

![GitHub Release Downloads](https://img.shields.io/github/downloads/JDawgTechie/Checksum-Checker/total?color=a855f7&labelColor=1e293b)

Checksum Checker is a free Windows desktop app for calculating file checksums and comparing them with an expected value. It supports CRC32, MD5, SHA-1, SHA-256, SHA-384, and SHA-512.

## Download

Both Windows x64 builds are available on the [Releases page](https://github.com/JDawgTechie/Checksum-Checker/releases/latest).

| Build | Runtime |
| --- | --- |
| Self-contained | Includes .NET. No separate runtime installation is needed. |
| Requires .NET 10 | Smaller download. Requires the [.NET 10 Windows Desktop Runtime for x64](https://dotnet.microsoft.com/download/dotnet/10.0). |

Extract the ZIP, then open `Checksum Checker.exe`. Drag a file onto the window. Enable the hash algorithms you want, then click a result to copy it. To check an expected value, copy it to the clipboard and click the **Verify** field.

## Build from source

On Windows, install Visual Studio with the .NET desktop development workload and the .NET 10 SDK. Open `Checksum Checker.sln` and build in Release configuration. The project publishes both x64 variants under `Checksum Checker/bin/Release`.

## License

[MIT](LICENSE)
