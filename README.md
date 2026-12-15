# NullFX CRC [![CI](https://github.com/nullfx/NullFX.CRC/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/nullfx/NullFX.CRC/actions/workflows/ci.yml) [![CodeQL](https://github.com/nullfx/NullFX.CRC/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/nullfx/NullFX.CRC/actions/workflows/codeql.yml) [![NuGet](https://img.shields.io/nuget/v/NullFX.CRC.svg)](https://www.nuget.org/packages/NullFX.CRC)

NullFX CRC is a fast, dependency-free set of CRC utilities written in native C# and released under the MIT License.

It implements 99 CRC algorithms, from CRC-1 to CRC-64: every polynomial in [Wikipedia's polynomial table](https://en.wikipedia.org/wiki/Cyclic_redundancy_check#Polynomial_representations), in each parameter set the [RevEng CRC catalogue](https://reveng.sourceforge.io/crc-catalogue/all.htm) registers for it, plus the Massa-K CRC-16. Every algorithm uses a pre-computed static table and is tested against the catalogue's published check value and against an independent implementation.

## NuGet:

[GitHub Package Page](https://github.com/nullfx/NullFX.CRC/packages)

[NuGet.org Package Page](https://www.nuget.org/packages/NullFX.CRC)

## Install

```sh
dotnet add package NullFX.CRC
```

Run this from the folder that contains your project file (or add the project path after `dotnet add`). The latest released version is installed; the NuGet badge above shows the current version.

Supported target frameworks: `netstandard2.0`, `netcoreapp3.1`, `net40`, `net45`, `net46`, `net47`, `net48`, `net6.0`, `net7.0`, `net8.0` and `net10.0`.

## Examples:

Each CRC library uses a common `ComputeChecksum` format. It accepts a byte array which can be obtained by converting text / numbers / structures etc into an array, then passing the byte array into `ComputeChecksum` for it's CRC.

The `ComputeChecksum` method also has a `params` argument parameter allowing individual bytes to be passed into the method one at a time rather than as an array.

If a checksum needs to be performed on a segment of an array, rather than creating a copy of the array to perform the CRC on, you can pass in the entire buffer and specify the section of the array in which to perform the CRC calculation, saving time and memory:

```csharp
// using text
var text = "I am string content";
// convert text to a byte array
var textBuffer = System.Text.Encoding.UTF8.GetBytes ( text );

// get the CRC for the text
var textCrc = NullFX.CRC.Crc32.ComputeChecksum ( textBuffer );
Console.WriteLine ( "Text CRC: {0:X8}", textCrc );


// use a large number
var aNumber = 0xDEADBEEF;
// convert that to a byte array
var numberBuffer = System.BitConverter.GetBytes ( aNumber );

// get the CRC for the number
var numberCrc = NullFX.CRC.Crc32.ComputeChecksum ( numberBuffer );
Console.WriteLine ( "Number CRC: {0:X8}", numberCrc );


// bytes as params
var randomCrc = NullFX.CRC.Crc32.ComputeChecksum ( 0x01, 0x02, 0x03, 0x04 );
Console.WriteLine ( "Random bytes CRC: {0:X8}", randomCrc );


/// checksum of a subset of an array. perform the CRC on bytes at indices
// 2, 3, 4 and 5
var bytes = new byte[] { 0xFE, 0x2C, 0xED, 0x4B, 0x88, 0x31, 0x07, 0xBE };
var segmentedBytesCrc = Crc32.ComputeChecksum ( bytes, 2, 4 );
Console.WriteLine ( "Segment of bytes CRC: {0:X8}", segmentedBytesCrc );
```

### Output:

```
Text CRC: 3AD00FD2
Number CRC: 1A5A601F
Random bytes CRC: B63CFBCD
Segment of bytes CRC: DB1A36A1
```

### Choosing an algorithm

Every algorithm has its own static class, named `Crc` + width + name (for example `Crc16Modbus`, `Crc32Iscsi` or `Crc64Xz`). When a width has more than one algorithm, a facade class (`Crc8`, `Crc16`, `Crc32`, `Crc64`, ...) can also compute any of them from an enum value (`Crc8Algorithm`, `Crc16Algorithm`, `Crc32Algorithm`, `Crc64Algorithm`, ...). Both give the same results:

```csharp
using NullFX.CRC;

var data = System.Text.Encoding.ASCII.GetBytes ( "123456789" );

// call an algorithm's class directly
ushort modbus = Crc16Modbus.ComputeChecksum ( data );                  // 0x4B37
uint crc32c = Crc32Iscsi.ComputeChecksum ( data );                     // 0xE3069283 (CRC-32C)
ulong crc64 = Crc64Xz.ComputeChecksum ( data );                        // 0x995DC9BBDF1939FA

// or choose the algorithm with the facade for its width
ushort kermit = Crc16.ComputeChecksum ( Crc16Algorithm.Kermit, data ); // 0x2189
byte maxim = Crc8.ComputeChecksum ( Crc8Algorithm.MaximDow, data );    // 0xA1

// a range of the array: bytes 2 to 5
ushort partial = Crc16Modbus.ComputeChecksum ( data, 2, 4 );
```

## API Information

Every algorithm class (for example `Crc16Kermit`) has the same members. `T` is the smallest unsigned type that holds the CRC: `byte` up to 8 bits, `ushort` up to 16, `uint` up to 32 and `ulong` up to 64.

- `ComputeChecksum` ( `params byte[]` bytes )
- `ComputeChecksum` ( `byte[]` bytes, `int` start, `int` length )
- `ComputeChecksum` ( `byte[]` bytes, `int` start, `int` length, `T` initialValue ): starts from `initialValue` instead of the algorithm's own initial value. It is given in the same unreflected form as the catalogue's `init` parameter.
- `const T Polynomial` and `const T InitialValue`: the algorithm's polynomial (normal form, without the top bit) and initial value.
- `const T InitialValue<Name>`: when other algorithms differ from this one only in their initial value, the class also has their initial values, named after them. Passing one as `initialValue` computes that algorithm. For example, CRC-16/XMODEM, CRC-16/IBM-3740 (CCITT-FALSE) and CRC-16/SPI-FUJITSU (AUG-CCITT) differ only in their initial value:

  ```csharp
  // CRC-16/IBM-3740 (CCITT-FALSE), the same result as Crc16Ibm3740.ComputeChecksum ( data )
  ushort ccittFalse = Crc16Xmodem.ComputeChecksum ( data, 0, data.Length, Crc16Xmodem.InitialValueIbm3740 );
  // the facades accept the same constants
  ushort augCcitt = Crc16.ComputeChecksum ( Crc16Algorithm.Ccitt, data, 0, data.Length, Crc16Xmodem.InitialValueSpiFujitsu );
  ```

Each facade (`Crc3`, `Crc4`, `Crc5`, `Crc6`, `Crc8`, `Crc10`, `Crc12`, `Crc14`, `Crc15`, `Crc16`, `Crc24`, `Crc32` and `Crc64`) has the same overloads, with an extra first parameter that chooses the algorithm:

- `ComputeChecksum` ( `CrcNNAlgorithm` algorithm, `params byte[]` bytes )
- `ComputeChecksum` ( `CrcNNAlgorithm` algorithm, `byte[]` bytes, `int` start, `int` length )
- `ComputeChecksum` ( `CrcNNAlgorithm` algorithm, `byte[]` bytes, `int` start, `int` length, `T` initialValue )

`Crc8` and `Crc32` also keep their original overloads without an algorithm, which compute CRC-8/DVB-S2 and CRC-32/ISO-HDLC as they always have. Their algorithm overloads take a `byte[]` rather than `params byte[]`, because a `params` overload would make existing calls such as `Crc8.ComputeChecksum ( 0, 1, 2 )` ambiguous.

`bytes` must not be null (`ArgumentNullException`), and the range must lie inside it (`ArgumentOutOfRangeException`). An empty array or range is valid; its CRC is the CRC of an empty message. An undefined algorithm value throws `UnknownAlgorithmException` from `Crc16`, as in 1.x, and `ArgumentOutOfRangeException` from the other facades.

### Upgrading from 1.x

Existing code keeps compiling and produces the same CRCs. In 2.0:

- `Crc16Algorithm` adds the catalogue names, with the same values as the 1.x names. `Standard`, `Ccitt` and `CcittKermit` are names these algorithms are widely known by, so they remain supported aliases. `CcittInitialValue0xFFFF` and `CcittInitialValue0x1D0F` still work but are marked `[Obsolete]` and will be removed in a future version; use `Ibm3740` (also known as CRC-16/CCITT-FALSE) and `SpiFujitsu` (also known as CRC-16/AUG-CCITT) instead:

  | 1.x name | Catalogue name | Algorithm class | 1.x name status |
  |---|---|---|---|
  | `Standard` | `Arc` | `Crc16Arc` | supported |
  | `Ccitt` | `Xmodem` | `Crc16Xmodem` | supported |
  | `CcittKermit` | `Kermit` | `Crc16Kermit` | supported |
  | `CcittInitialValue0xFFFF` | `Ibm3740` | `Crc16Ibm3740` | obsolete |
  | `CcittInitialValue0x1D0F` | `SpiFujitsu` | `Crc16SpiFujitsu` | obsolete |
  | `Dnp` | `Dnp` | `Crc16Dnp` | supported |
  | `Modbus` | `Modbus` | `Crc16Modbus` | supported |

- Empty input is now valid and returns the CRC of an empty message. In 1.x it threw `ArgumentOutOfRangeException`.
- A range that ends past the end of the array now throws `ArgumentOutOfRangeException`. In 1.x some such ranges threw `IndexOutOfRangeException` instead.
- The algorithms run several times faster for inputs of more than a few bytes, because they process 8 bytes per step ("slicing-by-8"). All eight lookup tables each algorithm needs are pre-computed literals in its class, so nothing is computed at load time.

## Supported algorithms

NullFX.CRC implements 99 algorithms, from CRC-1 to CRC-64, including CRC-8/MAXIM-DOW, CRC-16/MODBUS, CRC-16/KERMIT, CRC-16/XMODEM, CRC-16/IBM-3740 (CCITT-FALSE), CRC-32, CRC-32C, CRC-32/MPEG-2 and CRC-64/XZ. The [Supported Algorithms](https://github.com/nullfx/NullFX.CRC/wiki#supported-algorithms) section of the wiki lists every algorithm with its class, enum value, parameters, check value, other names it is known by and related initial value constants.

**Note**: this repository is also mirrored on [GitLab](https://gitlab.com/nullfx-crc/nullfx.crc)

## Benchmarks

_BenchmarkDotNet ShortRun results for v2.0.0, run locally on an Apple M3 Pro (Arm64). Later releases replace them with results from the release workflow's GitHub-hosted runner. Absolute timings vary between runs and machines; compare rows within a table._

```

BenchmarkDotNet v0.15.8, macOS 27.2.1 (26B131) [Darwin 27.2.0]
Apple M3 Pro, 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  IterationTime=250ms  
LaunchCount=1  WarmupCount=3  

```
| Method              | Algorithm                | Mean        | Error        | StdDev    | Ratio | RatioSD |
|-------------------- |------------------------- |------------:|-------------:|----------:|------:|--------:|
| **NullFxCrc**           | **CRC-1**                    |    **572.8 ns** |      **4.96 ns** |   **0.27 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-1                    | 19,206.8 ns |  7,596.03 ns | 416.36 ns | 33.53 |    0.63 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-3/GSM**                |    **578.8 ns** |    **166.13 ns** |   **9.11 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-3/GSM                | 19,036.9 ns |  7,657.62 ns | 419.74 ns | 32.89 |    0.77 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-3/ROHC**               |    **544.0 ns** |      **1.90 ns** |   **0.10 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-3/ROHC               | 16,440.4 ns |    975.05 ns |  53.45 ns | 30.22 |    0.09 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-4/G-704**              |    **542.4 ns** |     **17.24 ns** |   **0.94 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-4/G-704              | 16,453.8 ns |  1,227.70 ns |  67.29 ns | 30.33 |    0.12 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-4/INTERLAKEN**         |    **574.7 ns** |     **24.76 ns** |   **1.36 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-4/INTERLAKEN         | 18,739.1 ns |    116.61 ns |   6.39 ns | 32.61 |    0.07 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-5/EPC-C1G2**           |    **572.4 ns** |      **2.60 ns** |   **0.14 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-5/EPC-C1G2           | 18,702.5 ns |    175.38 ns |   9.61 ns | 32.67 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-5/G-704**              |    **556.6 ns** |    **281.79 ns** |  **15.45 ns** |  **1.00** |    **0.03** |
| DataHashFunctionCrc | CRC-5/G-704              | 17,061.1 ns | 12,975.54 ns | 711.23 ns | 30.67 |    1.33 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-5/USB**                |    **556.4 ns** |    **301.52 ns** |  **16.53 ns** |  **1.00** |    **0.04** |
| DataHashFunctionCrc | CRC-5/USB                | 16,969.7 ns |  7,815.95 ns | 428.42 ns | 30.52 |    1.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-6/CDMA2000-A**         |    **592.3 ns** |    **431.12 ns** |  **23.63 ns** |  **1.00** |    **0.05** |
| DataHashFunctionCrc | CRC-6/CDMA2000-A         | 19,326.3 ns | 14,343.81 ns | 786.23 ns | 32.66 |    1.59 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-6/CDMA2000-B**         |    **574.7 ns** |     **36.17 ns** |   **1.98 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-6/CDMA2000-B         | 18,726.4 ns |    852.70 ns |  46.74 ns | 32.59 |    0.12 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-6/DARC**               |    **557.5 ns** |    **292.69 ns** |  **16.04 ns** |  **1.00** |    **0.03** |
| DataHashFunctionCrc | CRC-6/DARC               | 16,200.7 ns |    180.62 ns |   9.90 ns | 29.08 |    0.71 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-6/G-704**              |    **543.9 ns** |     **16.60 ns** |   **0.91 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-6/G-704              | 16,386.4 ns |    433.29 ns |  23.75 ns | 30.13 |    0.06 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-6/GSM**                |    **572.8 ns** |     **15.36 ns** |   **0.84 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-6/GSM                | 18,882.8 ns |  2,158.19 ns | 118.30 ns | 32.96 |    0.18 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-7/MMC**                |    **573.7 ns** |     **17.98 ns** |   **0.99 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-7/MMC                | 18,705.9 ns |    939.48 ns |  51.50 ns | 32.61 |    0.09 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/AUTOSAR**            |    **572.7 ns** |      **5.13 ns** |   **0.28 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/AUTOSAR            |  2,347.4 ns |     83.45 ns |   4.57 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/BLUETOOTH**          |    **540.8 ns** |     **16.96 ns** |   **0.93 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/BLUETOOTH          |  3,437.7 ns |     55.77 ns |   3.06 ns |  6.36 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/CDMA2000**           |    **572.7 ns** |     **16.59 ns** |   **0.91 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/CDMA2000           |  2,350.1 ns |     79.19 ns |   4.34 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/DARC**               |    **541.0 ns** |      **6.80 ns** |   **0.37 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/DARC               |  3,486.6 ns |     60.01 ns |   3.29 ns |  6.45 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/DVB-S2**             |    **573.7 ns** |      **7.18 ns** |   **0.39 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/DVB-S2             |  2,354.5 ns |     67.11 ns |   3.68 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/GSM-A**              |    **573.8 ns** |     **17.48 ns** |   **0.96 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/GSM-A              |  2,288.8 ns |     18.30 ns |   1.00 ns |  3.99 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/GSM-B**              |    **583.1 ns** |     **95.66 ns** |   **5.24 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-8/GSM-B              |  2,290.6 ns |     43.10 ns |   2.36 ns |  3.93 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/HITAG**              |    **575.8 ns** |    **116.22 ns** |   **6.37 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-8/HITAG              |  2,335.9 ns |     90.32 ns |   4.95 ns |  4.06 |    0.04 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/I-432-1**            |    **573.6 ns** |     **26.62 ns** |   **1.46 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/I-432-1            |  2,352.7 ns |    165.35 ns |   9.06 ns |  4.10 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/I-CODE**             |    **572.3 ns** |      **2.14 ns** |   **0.12 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/I-CODE             |  2,346.1 ns |     34.21 ns |   1.88 ns |  4.10 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/LTE**                |    **571.8 ns** |      **7.73 ns** |   **0.42 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/LTE                |  2,337.3 ns |    226.16 ns |  12.40 ns |  4.09 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/MAXIM-DOW**          |    **541.1 ns** |      **5.74 ns** |   **0.31 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/MAXIM-DOW          |  3,442.0 ns |     74.06 ns |   4.06 ns |  6.36 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/MIFARE-MAD**         |    **572.0 ns** |      **3.82 ns** |   **0.21 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/MIFARE-MAD         |  2,267.9 ns |     11.86 ns |   0.65 ns |  3.96 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/NRSC-5**             |    **571.7 ns** |     **12.53 ns** |   **0.69 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/NRSC-5             |  2,359.0 ns |    771.19 ns |  42.27 ns |  4.13 |    0.06 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/OPENSAFETY**         |    **642.5 ns** |    **454.44 ns** |  **24.91 ns** |  **1.00** |    **0.05** |
| DataHashFunctionCrc | CRC-8/OPENSAFETY         |  2,363.3 ns |    208.30 ns |  11.42 ns |  3.68 |    0.12 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/ROHC**               |    **541.6 ns** |      **5.69 ns** |   **0.31 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/ROHC               |  3,475.0 ns |     67.92 ns |   3.72 ns |  6.42 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/SAE-J1850**          |    **573.6 ns** |      **9.79 ns** |   **0.54 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/SAE-J1850          |  2,351.3 ns |     50.03 ns |   2.74 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/SMBUS**              |    **573.1 ns** |      **4.86 ns** |   **0.27 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/SMBUS              |  2,333.2 ns |     82.68 ns |   4.53 ns |  4.07 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/TECH-3250**          |    **543.1 ns** |     **11.39 ns** |   **0.62 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/TECH-3250          |  3,450.4 ns |    320.16 ns |  17.55 ns |  6.35 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-8/WCDMA**              |    **541.8 ns** |     **14.50 ns** |   **0.80 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-8/WCDMA              |  3,452.7 ns |    318.60 ns |  17.46 ns |  6.37 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-10/ATM**               |    **576.6 ns** |     **48.62 ns** |   **2.67 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-10/ATM               |  2,351.0 ns |     84.39 ns |   4.63 ns |  4.08 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-10/CDMA2000**          |    **572.1 ns** |     **20.85 ns** |   **1.14 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-10/CDMA2000          |  2,335.9 ns |     70.81 ns |   3.88 ns |  4.08 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-10/GSM**               |    **574.0 ns** |      **6.48 ns** |   **0.36 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-10/GSM               |  2,329.0 ns |     33.23 ns |   1.82 ns |  4.06 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-11/FLEXRAY**           |    **572.9 ns** |     **37.26 ns** |   **2.04 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-11/FLEXRAY           |  2,345.3 ns |     67.61 ns |   3.71 ns |  4.09 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-12/CDMA2000**          |    **573.4 ns** |     **19.24 ns** |   **1.05 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-12/CDMA2000          |  2,366.5 ns |     54.62 ns |   2.99 ns |  4.13 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-12/DECT**              |    **573.0 ns** |      **5.16 ns** |   **0.28 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-12/DECT              |  2,354.6 ns |     58.44 ns |   3.20 ns |  4.11 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-12/GSM**               |    **572.3 ns** |      **7.91 ns** |   **0.43 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-12/GSM               |  2,357.5 ns |     50.62 ns |   2.77 ns |  4.12 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-12/UMTS**              |    **579.2 ns** |     **11.92 ns** |   **0.65 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-12/UMTS              |  2,366.6 ns |    144.51 ns |   7.92 ns |  4.09 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-13/BBC**               |    **574.9 ns** |     **17.63 ns** |   **0.97 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-13/BBC               |  2,325.0 ns |    140.91 ns |   7.72 ns |  4.04 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-14/DARC**              |    **542.2 ns** |     **29.75 ns** |   **1.63 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-14/DARC              |  3,447.2 ns |    121.96 ns |   6.68 ns |  6.36 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-14/GSM**               |    **575.4 ns** |     **33.93 ns** |   **1.86 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-14/GSM               |  2,392.2 ns |  1,209.62 ns |  66.30 ns |  4.16 |    0.10 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-15/CAN**               |    **574.6 ns** |     **11.51 ns** |   **0.63 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-15/CAN               |  2,353.7 ns |     47.79 ns |   2.62 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-15/MPT1327**           |    **575.4 ns** |     **61.32 ns** |   **3.36 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-15/MPT1327           |  2,376.7 ns |    226.19 ns |  12.40 ns |  4.13 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/ARC**               |    **542.1 ns** |      **7.09 ns** |   **0.39 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/ARC               |  3,506.2 ns |     93.67 ns |   5.13 ns |  6.47 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/CDMA2000**          |    **571.8 ns** |      **3.06 ns** |   **0.17 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/CDMA2000          |  2,349.9 ns |    116.95 ns |   6.41 ns |  4.11 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/CMS**               |    **573.4 ns** |     **11.88 ns** |   **0.65 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/CMS               |  2,330.2 ns |     47.78 ns |   2.62 ns |  4.06 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/DDS-110**           |    **577.8 ns** |     **84.11 ns** |   **4.61 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-16/DDS-110           |  2,333.8 ns |    183.64 ns |  10.07 ns |  4.04 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/DECT-R**            |    **573.7 ns** |     **17.68 ns** |   **0.97 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/DECT-R            |  2,345.4 ns |    493.29 ns |  27.04 ns |  4.09 |    0.04 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/DECT-X**            |    **573.7 ns** |     **29.16 ns** |   **1.60 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/DECT-X            |  2,384.6 ns |  1,010.97 ns |  55.41 ns |  4.16 |    0.08 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/DNP**               |    **540.8 ns** |     **13.97 ns** |   **0.77 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/DNP               |  3,449.2 ns |     11.18 ns |   0.61 ns |  6.38 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/EN-13757**          |    **574.3 ns** |      **3.63 ns** |   **0.20 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/EN-13757          |  2,349.6 ns |     19.09 ns |   1.05 ns |  4.09 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/GENIBUS**           |    **573.4 ns** |     **16.06 ns** |   **0.88 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/GENIBUS           |  2,348.3 ns |     82.12 ns |   4.50 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/GSM**               |    **572.4 ns** |     **12.57 ns** |   **0.69 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/GSM               |  2,351.8 ns |     15.06 ns |   0.83 ns |  4.11 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/IBM-3740**          |    **574.4 ns** |      **5.99 ns** |   **0.33 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/IBM-3740          |  2,357.2 ns |    162.09 ns |   8.88 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/IBM-SDLC**          |    **542.4 ns** |     **15.60 ns** |   **0.86 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/IBM-SDLC          |  3,457.3 ns |     54.35 ns |   2.98 ns |  6.37 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/ISO-IEC-14443-3-A** |    **542.0 ns** |      **8.57 ns** |   **0.47 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/ISO-IEC-14443-3-A |  3,529.9 ns |    976.60 ns |  53.53 ns |  6.51 |    0.09 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/KERMIT**            |    **540.7 ns** |      **4.38 ns** |   **0.24 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/KERMIT            |  3,448.5 ns |    137.37 ns |   7.53 ns |  6.38 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/M17**               |    **573.5 ns** |     **14.17 ns** |   **0.78 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/M17               |  2,352.9 ns |     32.27 ns |   1.77 ns |  4.10 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/MAXIM-DOW**         |    **540.9 ns** |     **12.34 ns** |   **0.68 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/MAXIM-DOW         |  3,445.9 ns |    172.51 ns |   9.46 ns |  6.37 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/MCRF4XX**           |    **541.6 ns** |      **6.02 ns** |   **0.33 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/MCRF4XX           |  3,440.2 ns |     76.60 ns |   4.20 ns |  6.35 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/MODBUS**            |    **544.1 ns** |      **2.78 ns** |   **0.15 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/MODBUS            |  3,461.8 ns |     94.50 ns |   5.18 ns |  6.36 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/OPENSAFETY-A**      |    **575.3 ns** |     **20.96 ns** |   **1.15 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/OPENSAFETY-A      |  2,353.3 ns |     30.48 ns |   1.67 ns |  4.09 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/OPENSAFETY-B**      |    **572.5 ns** |      **6.95 ns** |   **0.38 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/OPENSAFETY-B      |  2,353.9 ns |     40.13 ns |   2.20 ns |  4.11 |    0.00 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/PROFIBUS**          |    **576.1 ns** |     **26.04 ns** |   **1.43 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-16/PROFIBUS          |  2,347.5 ns |    164.43 ns |   9.01 ns |  4.07 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/RIELLO**            |    **551.5 ns** |    **233.52 ns** |  **12.80 ns** |  **1.00** |    **0.03** |
| DataHashFunctionCrc | CRC-16/RIELLO            |  3,622.7 ns |  1,997.74 ns | 109.50 ns |  6.57 |    0.22 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/SPI-FUJITSU**       |    **577.1 ns** |     **93.79 ns** |   **5.14 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-16/SPI-FUJITSU       |  2,289.6 ns |     31.79 ns |   1.74 ns |  3.97 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/T10-DIF**           |    **596.8 ns** |    **661.38 ns** |  **36.25 ns** |  **1.00** |    **0.07** |
| DataHashFunctionCrc | CRC-16/T10-DIF           |  2,383.1 ns |  1,369.18 ns |  75.05 ns |  4.00 |    0.23 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/TMS37157**          |    **577.0 ns** |     **65.31 ns** |   **3.58 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-16/TMS37157          |  3,459.8 ns |     34.43 ns |   1.89 ns |  6.00 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/UMTS**              |    **582.5 ns** |     **74.58 ns** |   **4.09 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-16/UMTS              |  2,424.8 ns |  1,354.03 ns |  74.22 ns |  4.16 |    0.11 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/USB**               |    **576.8 ns** |    **368.84 ns** |  **20.22 ns** |  **1.00** |    **0.04** |
| DataHashFunctionCrc | CRC-16/USB               |  3,466.7 ns |     41.23 ns |   2.26 ns |  6.02 |    0.19 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-16/XMODEM**            |    **582.8 ns** |    **242.52 ns** |  **13.29 ns** |  **1.00** |    **0.03** |
| DataHashFunctionCrc | CRC-16/XMODEM            |  2,422.8 ns |  1,194.48 ns |  65.47 ns |  4.16 |    0.13 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-17/CAN-FD**            |    **542.2 ns** |     **36.09 ns** |   **1.98 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-17/CAN-FD            |  2,308.6 ns |    206.68 ns |  11.33 ns |  4.26 |    0.02 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-21/CAN-FD**            |    **542.7 ns** |     **12.90 ns** |   **0.71 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-21/CAN-FD            |  2,297.5 ns |    125.49 ns |   6.88 ns |  4.23 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/FLEXRAY-A**         |    **544.3 ns** |     **28.81 ns** |   **1.58 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-24/FLEXRAY-A         |  2,355.4 ns |    106.89 ns |   5.86 ns |  4.33 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/FLEXRAY-B**         |    **550.0 ns** |    **160.32 ns** |   **8.79 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-24/FLEXRAY-B         |  2,341.4 ns |    122.22 ns |   6.70 ns |  4.26 |    0.06 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/LTE-A**             |    **543.4 ns** |     **28.22 ns** |   **1.55 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-24/LTE-A             |  2,329.8 ns |    114.70 ns |   6.29 ns |  4.29 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/LTE-B**             |    **540.2 ns** |      **8.61 ns** |   **0.47 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-24/LTE-B             |  2,364.8 ns |     94.11 ns |   5.16 ns |  4.38 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/OPENPGP**           |    **550.1 ns** |    **306.19 ns** |  **16.78 ns** |  **1.00** |    **0.04** |
| DataHashFunctionCrc | CRC-24/OPENPGP           |  2,439.5 ns |  1,192.50 ns |  65.36 ns |  4.44 |    0.15 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-24/OS-9**              |    **550.5 ns** |     **74.79 ns** |   **4.10 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-24/OS-9              |  2,335.0 ns |    169.74 ns |   9.30 ns |  4.24 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-30/CDMA**              |    **541.4 ns** |     **16.82 ns** |   **0.92 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-30/CDMA              |  2,389.5 ns |  1,219.49 ns |  66.84 ns |  4.41 |    0.11 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/AIXM**              |    **558.2 ns** |    **208.17 ns** |  **11.41 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-32/AIXM              |  2,514.8 ns |    247.46 ns |  13.56 ns |  4.51 |    0.08 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/BZIP2**             |    **549.2 ns** |    **133.79 ns** |   **7.33 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-32/BZIP2             |  2,300.7 ns |     89.00 ns |   4.88 ns |  4.19 |    0.05 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/CKSUM**             |    **540.8 ns** |     **40.76 ns** |   **2.23 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-32/CKSUM             |  2,377.5 ns |  1,986.68 ns | 108.90 ns |  4.40 |    0.18 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/ISCSI**             |    **551.3 ns** |    **149.37 ns** |   **8.19 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-32/ISCSI             |  3,468.9 ns |     77.28 ns |   4.24 ns |  6.29 |    0.08 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/ISO-HDLC**          |    **547.3 ns** |    **259.54 ns** |  **14.23 ns** |  **1.00** |    **0.03** |
| DataHashFunctionCrc | CRC-32/ISO-HDLC          |  3,494.2 ns |    681.21 ns |  37.34 ns |  6.39 |    0.15 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/JAMCRC**            |    **540.6 ns** |      **5.42 ns** |   **0.30 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-32/JAMCRC            |  3,452.8 ns |     87.37 ns |   4.79 ns |  6.39 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/MEF**               |    **545.1 ns** |    **128.07 ns** |   **7.02 ns** |  **1.00** |    **0.02** |
| DataHashFunctionCrc | CRC-32/MEF               |  3,452.8 ns |     32.57 ns |   1.79 ns |  6.34 |    0.07 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-32/MPEG-2**            |    **542.3 ns** |     **32.35 ns** |   **1.77 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-32/MPEG-2            |  2,330.3 ns |     38.63 ns |   2.12 ns |  4.30 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-40/GSM**               |    **588.1 ns** |      **8.13 ns** |   **0.45 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-40/GSM               |  2,354.7 ns |    130.89 ns |   7.17 ns |  4.00 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-64/ECMA-182**          |    **590.1 ns** |     **96.43 ns** |   **5.29 ns** |  **1.00** |    **0.01** |
| DataHashFunctionCrc | CRC-64/ECMA-182          |  2,291.1 ns |     63.23 ns |   3.47 ns |  3.88 |    0.03 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-64/GO-ISO**            |    **557.8 ns** |      **7.73 ns** |   **0.42 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-64/GO-ISO            |  3,466.8 ns |    125.01 ns |   6.85 ns |  6.22 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-64/NVME**              |    **560.6 ns** |     **11.18 ns** |   **0.61 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-64/NVME              |  3,471.3 ns |     52.51 ns |   2.88 ns |  6.19 |    0.01 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-64/WE**                |    **587.1 ns** |     **15.73 ns** |   **0.86 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-64/WE                |  2,368.4 ns |    562.36 ns |  30.82 ns |  4.03 |    0.05 |
|                     |                          |             |              |           |       |         |
| **NullFxCrc**           | **CRC-64/XZ**                |    **560.1 ns** |     **18.90 ns** |   **1.04 ns** |  **1.00** |    **0.00** |
| DataHashFunctionCrc | CRC-64/XZ                |  3,481.8 ns |    284.44 ns |  15.59 ns |  6.22 |    0.03 |

```

BenchmarkDotNet v0.15.8, macOS 27.2.1 (26B131) [Darwin 27.2.0]
Apple M3 Pro, 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                 | ArraySize | Mean          | Error       | StdDev     |
|----------------------- |---------- |--------------:|------------:|-----------:|
| **NullFxCrc8**             | **10**        |     **2.6064 ns** |   **0.2805 ns** |  **0.0154 ns** |
| NullFxCrc16            | 10        |     3.7520 ns |   0.2931 ns |  0.0161 ns |
| NullFxCrc32            | 10        |     3.9660 ns |   0.2655 ns |  0.0146 ns |
| DataHashFunctionCrc8   | 10        |    41.4768 ns |   0.4609 ns |  0.0253 ns |
| DataHashFunctionCrc16  | 10        |    52.3414 ns |   6.3595 ns |  0.3486 ns |
| DataHashFunctionCrc32  | 10        |    58.3150 ns |   6.6422 ns |  0.3641 ns |
| SystemIoHashingCrc32   | 10        |     0.4983 ns |   0.1007 ns |  0.0055 ns |
| Crc32NetCrc32          | 10        |     7.5291 ns |   1.3294 ns |  0.0729 ns |
| NullFxCrc32C           | 10        |     3.8969 ns |   0.1877 ns |  0.0103 ns |
| DataHashFunctionCrc32C | 10        |    56.4553 ns |   4.1916 ns |  0.2298 ns |
| Crc32NetCrc32C         | 10        |     7.5761 ns |   1.0941 ns |  0.0600 ns |
| NullFxCrc64            | 10        |     3.8763 ns |   0.7755 ns |  0.0425 ns |
| DataHashFunctionCrc64  | 10        |    42.1275 ns |   0.9495 ns |  0.0520 ns |
| SystemIoHashingCrc64   | 10        |     4.7870 ns |   0.5461 ns |  0.0299 ns |
| NullFxCrc16MassaK      | 10        |     3.4704 ns |   0.3085 ns |  0.0169 ns |
| **NullFxCrc8**             | **100**       |    **47.5094 ns** |   **1.8502 ns** |  **0.1014 ns** |
| NullFxCrc16            | 100       |    50.7818 ns |   5.1613 ns |  0.2829 ns |
| NullFxCrc32            | 100       |    51.1556 ns |   3.0322 ns |  0.1662 ns |
| DataHashFunctionCrc8   | 100       |   243.2650 ns |  16.9999 ns |  0.9318 ns |
| DataHashFunctionCrc16  | 100       |   348.7679 ns |   4.4017 ns |  0.2413 ns |
| DataHashFunctionCrc32  | 100       |   357.1391 ns |  38.6113 ns |  2.1164 ns |
| SystemIoHashingCrc32   | 100       |     5.0426 ns |   2.1025 ns |  0.1152 ns |
| Crc32NetCrc32          | 100       |    32.7101 ns |   2.2033 ns |  0.1208 ns |
| NullFxCrc32C           | 100       |    51.1778 ns |   8.7844 ns |  0.4815 ns |
| DataHashFunctionCrc32C | 100       |   373.3841 ns | 137.5457 ns |  7.5393 ns |
| Crc32NetCrc32C         | 100       |    33.2093 ns |  17.4664 ns |  0.9574 ns |
| NullFxCrc64            | 100       |    53.4672 ns |  16.7542 ns |  0.9184 ns |
| DataHashFunctionCrc64  | 100       |   242.3873 ns |  14.1766 ns |  0.7771 ns |
| SystemIoHashingCrc64   | 100       |     5.7789 ns |   0.1886 ns |  0.0103 ns |
| NullFxCrc16MassaK      | 100       |    49.8277 ns |  12.0580 ns |  0.6609 ns |
| **NullFxCrc8**             | **1000**      |   **553.4614 ns** |   **5.9326 ns** |  **0.3252 ns** |
| NullFxCrc16            | 1000      |   538.6863 ns | 347.6473 ns | 19.0557 ns |
| NullFxCrc32            | 1000      |   532.8379 ns | 196.5571 ns | 10.7740 ns |
| DataHashFunctionCrc8   | 1000      | 2,242.9564 ns | 138.6641 ns |  7.6006 ns |
| DataHashFunctionCrc16  | 1000      | 3,390.0915 ns | 540.6276 ns | 29.6336 ns |
| DataHashFunctionCrc32  | 1000      | 3,387.0397 ns | 130.3030 ns |  7.1423 ns |
| SystemIoHashingCrc32   | 1000      |    21.5860 ns |   2.1910 ns |  0.1201 ns |
| Crc32NetCrc32          | 1000      |   269.6244 ns |   2.6257 ns |  0.1439 ns |
| NullFxCrc32C           | 1000      |   527.0763 ns |   1.3437 ns |  0.0737 ns |
| DataHashFunctionCrc32C | 1000      | 3,383.8409 ns | 100.5039 ns |  5.5090 ns |
| Crc32NetCrc32C         | 1000      |   270.4910 ns |   2.6980 ns |  0.1479 ns |
| NullFxCrc64            | 1000      |   570.9569 ns |   4.4765 ns |  0.2454 ns |
| DataHashFunctionCrc64  | 1000      | 2,291.6312 ns |  67.2560 ns |  3.6865 ns |
| SystemIoHashingCrc64   | 1000      |    35.4602 ns |   5.0462 ns |  0.2766 ns |
| NullFxCrc16MassaK      | 1000      |   560.4635 ns |  24.5492 ns |  1.3456 ns |
