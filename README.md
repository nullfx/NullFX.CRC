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

_BenchmarkDotNet ShortRun results from the release build for v2.0.1 on a GitHub-hosted runner. Absolute timings vary between runs and machines; compare rows within a table._

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V45 2.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  IterationTime=100ms  
LaunchCount=1  WarmupCount=3  

```
| Method           | Algorithm                | Mean         | Error         | StdDev     | Ratio | RatioSD |
|----------------- |------------------------- |-------------:|--------------:|-----------:|------:|--------:|
| **NullFxCrc**        | **CRC-1**                    |    **547.08 ns** |    **184.738 ns** |  **10.126 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-1                    | 17,517.07 ns |  2,295.224 ns | 125.809 ns | 32.03 |    0.55 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-3/GSM**                |    **530.48 ns** |     **61.623 ns** |   **3.378 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-3/GSM                | 18,155.33 ns |    828.093 ns |  45.391 ns | 34.23 |    0.20 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-3/ROHC**               |    **497.20 ns** |     **66.728 ns** |   **3.658 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-3/ROHC               | 15,831.76 ns |  2,948.167 ns | 161.599 ns | 31.84 |    0.35 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-4/G-704**              |    **493.46 ns** |     **29.729 ns** |   **1.630 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-4/G-704              | 15,966.87 ns |  3,542.143 ns | 194.157 ns | 32.36 |    0.35 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-4/INTERLAKEN**         |    **526.81 ns** |    **107.479 ns** |   **5.891 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-4/INTERLAKEN         | 17,715.80 ns |  1,394.776 ns |  76.452 ns | 33.63 |    0.35 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-5/EPC-C1G2**           |    **542.04 ns** |     **23.975 ns** |   **1.314 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-5/EPC-C1G2           | 17,801.51 ns |  1,197.639 ns |  65.647 ns | 32.84 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-5/G-704**              |    **497.88 ns** |     **34.563 ns** |   **1.895 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-5/G-704              | 16,221.89 ns |  4,201.652 ns | 230.307 ns | 32.58 |    0.41 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-5/USB**                |    **494.88 ns** |     **47.602 ns** |   **2.609 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-5/USB                | 15,883.98 ns |    974.292 ns |  53.404 ns | 32.10 |    0.17 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-6/CDMA2000-A**         |    **533.55 ns** |     **44.421 ns** |   **2.435 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-6/CDMA2000-A         | 17,986.67 ns |  2,537.748 ns | 139.103 ns | 33.71 |    0.26 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-6/CDMA2000-B**         |    **529.11 ns** |     **92.664 ns** |   **5.079 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-6/CDMA2000-B         | 17,866.79 ns |  4,702.480 ns | 257.759 ns | 33.77 |    0.51 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-6/DARC**               |    **497.88 ns** |     **34.114 ns** |   **1.870 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-6/DARC               | 16,099.51 ns |  3,593.173 ns | 196.954 ns | 32.34 |    0.36 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-6/G-704**              |    **485.09 ns** |     **36.511 ns** |   **2.001 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-6/G-704              | 15,651.93 ns |  1,098.323 ns |  60.203 ns | 32.27 |    0.16 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-6/GSM**                |    **568.84 ns** |    **754.783 ns** |  **41.372 ns** |  **1.00** |    **0.09** |
| DataHashFunction | CRC-6/GSM                | 17,928.25 ns |  6,872.660 ns | 376.714 ns | 31.62 |    2.01 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-7/MMC**                |    **544.91 ns** |     **90.709 ns** |   **4.972 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-7/MMC                | 17,635.69 ns |  2,356.011 ns | 129.141 ns | 32.37 |    0.33 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/AUTOSAR**            |    **522.58 ns** |    **139.623 ns** |   **7.653 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/AUTOSAR            |  2,180.35 ns |  1,155.660 ns |  63.346 ns |  4.17 |    0.12 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/BLUETOOTH**          |    **487.28 ns** |    **349.421 ns** |  **19.153 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-8/BLUETOOTH          |  3,524.06 ns |    165.611 ns |   9.078 ns |  7.24 |    0.24 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/CDMA2000**           |    **525.17 ns** |    **126.794 ns** |   **6.950 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/CDMA2000           |  2,251.14 ns |    412.866 ns |  22.631 ns |  4.29 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/DARC**               |    **486.14 ns** |    **112.563 ns** |   **6.170 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/DARC               |  3,551.12 ns |    256.932 ns |  14.083 ns |  7.31 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/DVB-S2**             |    **560.04 ns** |    **158.801 ns** |   **8.704 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/DVB-S2             |  2,356.26 ns |    339.905 ns |  18.631 ns |  4.21 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/GSM-A**              |    **566.31 ns** |    **294.451 ns** |  **16.140 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-8/GSM-A              |  2,356.49 ns |    330.333 ns |  18.107 ns |  4.16 |    0.11 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/GSM-B**              |    **568.06 ns** |     **79.522 ns** |   **4.359 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-8/GSM-B              |  2,403.98 ns |  1,060.455 ns |  58.127 ns |  4.23 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/HITAG**              |    **627.86 ns** |    **713.080 ns** |  **39.086 ns** |  **1.00** |    **0.08** |
| DataHashFunction | CRC-8/HITAG              |  2,378.47 ns |  1,813.478 ns |  99.403 ns |  3.80 |    0.25 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/I-432-1**            |    **599.14 ns** |    **972.054 ns** |  **53.282 ns** |  **1.01** |    **0.11** |
| DataHashFunction | CRC-8/I-432-1            |  2,292.69 ns |    382.976 ns |  20.992 ns |  3.85 |    0.31 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/I-CODE**             |    **540.85 ns** |    **193.222 ns** |  **10.591 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/I-CODE             |  2,289.27 ns |    248.352 ns |  13.613 ns |  4.23 |    0.07 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/LTE**                |    **553.24 ns** |     **72.528 ns** |   **3.976 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-8/LTE                |  2,360.68 ns |    629.176 ns |  34.487 ns |  4.27 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/MAXIM-DOW**          |    **506.00 ns** |    **180.468 ns** |   **9.892 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/MAXIM-DOW          |  3,604.40 ns |    597.007 ns |  32.724 ns |  7.13 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/MIFARE-MAD**         |    **541.10 ns** |    **217.579 ns** |  **11.926 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-8/MIFARE-MAD         |  2,231.47 ns |    528.567 ns |  28.973 ns |  4.13 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/NRSC-5**             |    **563.48 ns** |    **380.762 ns** |  **20.871 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-8/NRSC-5             |  2,273.64 ns |    428.012 ns |  23.461 ns |  4.04 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/OPENSAFETY**         |    **538.33 ns** |    **529.743 ns** |  **29.037 ns** |  **1.00** |    **0.07** |
| DataHashFunction | CRC-8/OPENSAFETY         |  2,331.73 ns |    475.158 ns |  26.045 ns |  4.34 |    0.20 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/ROHC**               |    **527.57 ns** |    **752.856 ns** |  **41.267 ns** |  **1.00** |    **0.09** |
| DataHashFunction | CRC-8/ROHC               |  3,504.63 ns |    739.911 ns |  40.557 ns |  6.67 |    0.44 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/SAE-J1850**          |    **550.74 ns** |    **425.730 ns** |  **23.336 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-8/SAE-J1850          |  2,296.74 ns |    888.049 ns |  48.677 ns |  4.18 |    0.17 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/SMBUS**              |    **585.66 ns** |    **214.567 ns** |  **11.761 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-8/SMBUS              |  2,367.65 ns |    798.642 ns |  43.776 ns |  4.04 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/TECH-3250**          |    **518.84 ns** |    **374.560 ns** |  **20.531 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-8/TECH-3250          |  3,622.84 ns |    502.104 ns |  27.522 ns |  6.99 |    0.24 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-8/WCDMA**              |    **532.36 ns** |     **98.088 ns** |   **5.377 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-8/WCDMA              |  3,694.63 ns |    736.280 ns |  40.358 ns |  6.94 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-10/ATM**               |    **572.26 ns** |    **476.180 ns** |  **26.101 ns** |  **1.00** |    **0.06** |
| DataHashFunction | CRC-10/ATM               |  2,397.90 ns |    216.834 ns |  11.885 ns |  4.20 |    0.17 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-10/CDMA2000**          |    **557.62 ns** |    **275.328 ns** |  **15.092 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-10/CDMA2000          |  2,789.23 ns |  2,834.181 ns | 155.351 ns |  5.00 |    0.27 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-10/GSM**               |    **602.01 ns** |    **778.589 ns** |  **42.677 ns** |  **1.00** |    **0.09** |
| DataHashFunction | CRC-10/GSM               |  2,349.27 ns |    139.335 ns |   7.637 ns |  3.92 |    0.25 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-11/FLEXRAY**           |    **587.71 ns** |    **853.981 ns** |  **46.810 ns** |  **1.00** |    **0.10** |
| DataHashFunction | CRC-11/FLEXRAY           |  2,359.81 ns |    737.331 ns |  40.416 ns |  4.03 |    0.27 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-12/CDMA2000**          |    **546.08 ns** |    **362.761 ns** |  **19.884 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-12/CDMA2000          |  2,370.83 ns |    533.343 ns |  29.234 ns |  4.35 |    0.14 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-12/DECT**              |    **527.34 ns** |     **36.416 ns** |   **1.996 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-12/DECT              |  2,340.62 ns |    624.996 ns |  34.258 ns |  4.44 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-12/GSM**               |    **535.88 ns** |    **302.062 ns** |  **16.557 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-12/GSM               |  2,418.08 ns |  3,134.613 ns | 171.819 ns |  4.52 |    0.30 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-12/UMTS**              |    **532.10 ns** |     **25.301 ns** |   **1.387 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-12/UMTS              |  2,340.48 ns |    325.892 ns |  17.863 ns |  4.40 |    0.03 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-13/BBC**               |    **535.00 ns** |     **20.073 ns** |   **1.100 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-13/BBC               |  2,300.28 ns |    457.268 ns |  25.064 ns |  4.30 |    0.04 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-14/DARC**              |    **493.50 ns** |     **58.682 ns** |   **3.217 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-14/DARC              |  3,451.07 ns |    505.477 ns |  27.707 ns |  6.99 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-14/GSM**               |    **530.02 ns** |    **252.007 ns** |  **13.813 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-14/GSM               |  2,276.73 ns |    259.383 ns |  14.218 ns |  4.30 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-15/CAN**               |    **536.77 ns** |     **30.648 ns** |   **1.680 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-15/CAN               |  2,359.54 ns |  1,062.111 ns |  58.218 ns |  4.40 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-15/MPT1327**           |    **561.41 ns** |    **426.103 ns** |  **23.356 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-15/MPT1327           |  2,285.61 ns |    271.629 ns |  14.889 ns |  4.08 |    0.15 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/ARC**               |    **516.29 ns** |    **425.734 ns** |  **23.336 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-16/ARC               |  3,592.83 ns |    123.585 ns |   6.774 ns |  6.97 |    0.27 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/CDMA2000**          |    **540.70 ns** |    **245.957 ns** |  **13.482 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-16/CDMA2000          |  2,322.40 ns |    168.606 ns |   9.242 ns |  4.30 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/CMS**               |    **543.25 ns** |     **42.211 ns** |   **2.314 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/CMS               |  2,300.71 ns |    447.000 ns |  24.502 ns |  4.24 |    0.04 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/DDS-110**           |    **539.90 ns** |    **240.774 ns** |  **13.198 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-16/DDS-110           |  2,310.07 ns |    300.948 ns |  16.496 ns |  4.28 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/DECT-R**            |    **543.34 ns** |     **60.242 ns** |   **3.302 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/DECT-R            |  2,304.12 ns |    193.086 ns |  10.584 ns |  4.24 |    0.03 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/DECT-X**            |    **530.58 ns** |     **26.502 ns** |   **1.453 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-16/DECT-X            |  2,301.96 ns |    166.097 ns |   9.104 ns |  4.34 |    0.02 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/DNP**               |    **502.14 ns** |    **125.982 ns** |   **6.905 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-16/DNP               |  3,518.94 ns |     28.024 ns |   1.536 ns |  7.01 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/EN-13757**          |    **532.41 ns** |    **100.924 ns** |   **5.532 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/EN-13757          |  2,266.80 ns |    419.230 ns |  22.979 ns |  4.26 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/GENIBUS**           |    **535.39 ns** |    **253.336 ns** |  **13.886 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-16/GENIBUS           |  2,270.20 ns |    334.446 ns |  18.332 ns |  4.24 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/GSM**               |    **556.35 ns** |    **136.919 ns** |   **7.505 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-16/GSM               |  2,278.53 ns |  1,065.304 ns |  58.393 ns |  4.10 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/IBM-3740**          |    **527.70 ns** |    **267.519 ns** |  **14.664 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-16/IBM-3740          |  2,259.43 ns |    648.447 ns |  35.544 ns |  4.28 |    0.12 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/IBM-SDLC**          |    **500.59 ns** |    **152.272 ns** |   **8.347 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-16/IBM-SDLC          |  3,464.57 ns |    327.949 ns |  17.976 ns |  6.92 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/ISO-IEC-14443-3-A** |    **495.62 ns** |     **37.018 ns** |   **2.029 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/ISO-IEC-14443-3-A |  3,942.64 ns | 12,193.836 ns | 668.385 ns |  7.96 |    1.17 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/KERMIT**            |    **504.04 ns** |     **49.867 ns** |   **2.733 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/KERMIT            |  3,547.74 ns |    481.601 ns |  26.398 ns |  7.04 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/M17**               |    **525.28 ns** |     **40.519 ns** |   **2.221 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/M17               |  2,275.43 ns |    289.105 ns |  15.847 ns |  4.33 |    0.03 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/MAXIM-DOW**         |    **504.62 ns** |    **126.722 ns** |   **6.946 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-16/MAXIM-DOW         |  3,510.15 ns |    165.006 ns |   9.045 ns |  6.96 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/MCRF4XX**           |    **504.89 ns** |    **208.039 ns** |  **11.403 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-16/MCRF4XX           |  3,475.48 ns |    445.608 ns |  24.425 ns |  6.89 |    0.14 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/MODBUS**            |    **500.18 ns** |     **40.543 ns** |   **2.222 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/MODBUS            |  3,413.45 ns |    847.862 ns |  46.474 ns |  6.82 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/OPENSAFETY-A**      |    **535.13 ns** |    **318.866 ns** |  **17.478 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-16/OPENSAFETY-A      |  2,283.72 ns |    529.350 ns |  29.015 ns |  4.27 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/OPENSAFETY-B**      |    **526.80 ns** |    **146.002 ns** |   **8.003 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-16/OPENSAFETY-B      |  2,290.15 ns |    555.641 ns |  30.457 ns |  4.35 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/PROFIBUS**          |    **540.27 ns** |    **285.851 ns** |  **15.668 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-16/PROFIBUS          |  2,265.05 ns |    369.554 ns |  20.256 ns |  4.19 |    0.11 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/RIELLO**            |    **507.17 ns** |    **458.017 ns** |  **25.105 ns** |  **1.00** |    **0.06** |
| DataHashFunction | CRC-16/RIELLO            |  3,462.96 ns |    610.300 ns |  33.453 ns |  6.84 |    0.29 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/SPI-FUJITSU**       |    **531.78 ns** |    **438.893 ns** |  **24.057 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-16/SPI-FUJITSU       |  2,326.52 ns |  1,210.950 ns |  66.376 ns |  4.38 |    0.20 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/T10-DIF**           |    **533.98 ns** |     **56.736 ns** |   **3.110 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/T10-DIF           |  2,323.88 ns |    448.208 ns |  24.568 ns |  4.35 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/TMS37157**          |    **499.69 ns** |     **32.084 ns** |   **1.759 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-16/TMS37157          |  3,542.07 ns |  1,321.006 ns |  72.409 ns |  7.09 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/UMTS**              |    **519.43 ns** |     **75.594 ns** |   **4.144 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/UMTS              |  2,280.45 ns |    762.793 ns |  41.811 ns |  4.39 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/USB**               |    **499.47 ns** |    **391.317 ns** |  **21.449 ns** |  **1.00** |    **0.05** |
| DataHashFunction | CRC-16/USB               |  3,596.12 ns |  2,969.871 ns | 162.789 ns |  7.21 |    0.39 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/XMODEM**            |    **527.09 ns** |     **99.584 ns** |   **5.459 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-16/XMODEM            |  2,290.39 ns |    336.558 ns |  18.448 ns |  4.35 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-17/CAN-FD**            |    **507.96 ns** |    **283.735 ns** |  **15.552 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-17/CAN-FD            |  2,315.88 ns |    214.760 ns |  11.772 ns |  4.56 |    0.12 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-21/CAN-FD**            |    **513.16 ns** |    **177.941 ns** |   **9.754 ns** |  **1.00** |    **0.02** |
| DataHashFunction | CRC-21/CAN-FD            |  2,271.48 ns |    669.131 ns |  36.677 ns |  4.43 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/FLEXRAY-A**         |    **490.34 ns** |     **43.840 ns** |   **2.403 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-24/FLEXRAY-A         |  2,247.17 ns |    183.109 ns |  10.037 ns |  4.58 |    0.03 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/FLEXRAY-B**         |    **510.82 ns** |    **321.605 ns** |  **17.628 ns** |  **1.00** |    **0.04** |
| DataHashFunction | CRC-24/FLEXRAY-B         |  2,287.14 ns |    289.749 ns |  15.882 ns |  4.48 |    0.13 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/LTE-A**             |    **510.26 ns** |     **68.003 ns** |   **3.727 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-24/LTE-A             |  2,371.48 ns |  1,012.323 ns |  55.489 ns |  4.65 |    0.10 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/LTE-B**             |    **508.94 ns** |     **46.245 ns** |   **2.535 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-24/LTE-B             |  2,221.45 ns |    611.771 ns |  33.533 ns |  4.36 |    0.06 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/OPENPGP**           |    **503.16 ns** |    **215.765 ns** |  **11.827 ns** |  **1.00** |    **0.03** |
| DataHashFunction | CRC-24/OPENPGP           |  2,253.83 ns |    182.979 ns |  10.030 ns |  4.48 |    0.09 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-24/OS-9**              |    **496.12 ns** |     **78.033 ns** |   **4.277 ns** |  **1.00** |    **0.01** |
| DataHashFunction | CRC-24/OS-9              |  2,289.43 ns |  1,164.232 ns |  63.815 ns |  4.61 |    0.12 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-30/CDMA**              |    **529.48 ns** |    **602.441 ns** |  **33.022 ns** |  **1.00** |    **0.08** |
| DataHashFunction | CRC-30/CDMA              |  2,248.58 ns |    218.090 ns |  11.954 ns |  4.26 |    0.24 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/AIXM**              |    **499.44 ns** |     **75.337 ns** |   **4.129 ns** |  **1.00** |    **0.01** |
| SystemIoHashing  | CRC-32/AIXM              |     69.31 ns |      7.071 ns |   0.388 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/AIXM              |  2,288.44 ns |    709.573 ns |  38.894 ns |  4.58 |    0.07 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/BZIP2**             |    **504.69 ns** |    **189.742 ns** |  **10.400 ns** |  **1.00** |    **0.03** |
| SystemIoHashing  | CRC-32/BZIP2             |     69.10 ns |     10.501 ns |   0.576 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/BZIP2             |  2,228.64 ns |    253.533 ns |  13.897 ns |  4.42 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/CKSUM**             |    **493.06 ns** |     **54.043 ns** |   **2.962 ns** |  **1.00** |    **0.01** |
| SystemIoHashing  | CRC-32/CKSUM             |     69.78 ns |     46.519 ns |   2.550 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/CKSUM             |  2,243.18 ns |    218.414 ns |  11.972 ns |  4.55 |    0.03 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/ISCSI**             |    **488.47 ns** |     **49.396 ns** |   **2.708 ns** |  **1.00** |    **0.01** |
| SystemIoHashing  | CRC-32/ISCSI             |     70.46 ns |     50.097 ns |   2.746 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/ISCSI             |  3,451.86 ns |    488.320 ns |  26.766 ns |  7.07 |    0.06 |
| Crc32Net         | CRC-32/ISCSI             |     37.46 ns |      8.481 ns |   0.465 ns |  0.08 |    0.00 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/ISO-HDLC**          |    **491.19 ns** |    **115.035 ns** |   **6.305 ns** |  **1.00** |    **0.02** |
| SystemIoHashing  | CRC-32/ISO-HDLC          |     72.00 ns |    141.635 ns |   7.763 ns |  0.15 |    0.01 |
| DataHashFunction | CRC-32/ISO-HDLC          |  3,449.76 ns |    398.877 ns |  21.864 ns |  7.02 |    0.09 |
| Crc32Net         | CRC-32/ISO-HDLC          |     67.01 ns |      4.364 ns |   0.239 ns |  0.14 |    0.00 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/JAMCRC**            |    **500.48 ns** |    **239.711 ns** |  **13.139 ns** |  **1.00** |    **0.03** |
| SystemIoHashing  | CRC-32/JAMCRC            |     69.83 ns |     38.292 ns |   2.099 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/JAMCRC            |  3,470.46 ns |    543.108 ns |  29.770 ns |  6.94 |    0.16 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/MEF**               |    **512.58 ns** |    **577.385 ns** |  **31.648 ns** |  **1.00** |    **0.07** |
| SystemIoHashing  | CRC-32/MEF               |     69.73 ns |     19.004 ns |   1.042 ns |  0.14 |    0.01 |
| DataHashFunction | CRC-32/MEF               |  3,529.81 ns |     94.033 ns |   5.154 ns |  6.90 |    0.36 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-32/MPEG-2**            |    **496.57 ns** |     **38.925 ns** |   **2.134 ns** |  **1.00** |    **0.01** |
| SystemIoHashing  | CRC-32/MPEG-2            |     68.46 ns |      1.986 ns |   0.109 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-32/MPEG-2            |  2,232.11 ns |    538.039 ns |  29.492 ns |  4.50 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-40/GSM**               |    **540.02 ns** |     **37.850 ns** |   **2.075 ns** |  **1.00** |    **0.00** |
| DataHashFunction | CRC-40/GSM               |  2,259.94 ns |    486.917 ns |  26.690 ns |  4.18 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-64/ECMA-182**          |    **536.50 ns** |    **179.317 ns** |   **9.829 ns** |  **1.00** |    **0.02** |
| SystemIoHashing  | CRC-64/ECMA-182          |     68.31 ns |     14.377 ns |   0.788 ns |  0.13 |    0.00 |
| DataHashFunction | CRC-64/ECMA-182          |  2,239.20 ns |     69.706 ns |   3.821 ns |  4.17 |    0.07 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-64/GO-ISO**            |    **498.60 ns** |     **39.415 ns** |   **2.160 ns** |  **1.00** |    **0.01** |
| SystemIoHashing  | CRC-64/GO-ISO            |     67.66 ns |      6.552 ns |   0.359 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-64/GO-ISO            |  3,519.50 ns |    430.313 ns |  23.587 ns |  7.06 |    0.05 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-64/NVME**              |    **537.43 ns** |    **613.471 ns** |  **33.626 ns** |  **1.00** |    **0.08** |
| SystemIoHashing  | CRC-64/NVME              |     70.78 ns |     46.871 ns |   2.569 ns |  0.13 |    0.01 |
| DataHashFunction | CRC-64/NVME              |  3,505.19 ns |    439.985 ns |  24.117 ns |  6.54 |    0.36 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-64/WE**                |    **540.42 ns** |    **144.744 ns** |   **7.934 ns** |  **1.00** |    **0.02** |
| SystemIoHashing  | CRC-64/WE                |     70.37 ns |     47.642 ns |   2.611 ns |  0.13 |    0.00 |
| DataHashFunction | CRC-64/WE                |  2,261.25 ns |    727.977 ns |  39.903 ns |  4.18 |    0.08 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-64/XZ**                |    **505.04 ns** |    **221.420 ns** |  **12.137 ns** |  **1.00** |    **0.03** |
| SystemIoHashing  | CRC-64/XZ                |     70.37 ns |     20.637 ns |   1.131 ns |  0.14 |    0.00 |
| DataHashFunction | CRC-64/XZ                |  3,468.03 ns |  1,650.142 ns |  90.450 ns |  6.87 |    0.21 |
|                  |                          |              |               |            |       |         |
| **NullFxCrc**        | **CRC-16/MASSA-K**           |    **535.42 ns** |    **166.138 ns** |   **9.107 ns** |  **1.00** |    **0.02** |

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26100.33828/24H2/2024Update/HudsonValley) (Hyper-V)
AMD EPYC 9V45 2.60GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                 | ArraySize | Mean         | Error       | StdDev     |
|----------------------- |---------- |-------------:|------------:|-----------:|
| **NullFxCrc8**             | **10**        |     **4.333 ns** |   **1.2299 ns** |  **0.0674 ns** |
| NullFxCrc16            | 10        |     7.810 ns |   9.1654 ns |  0.5024 ns |
| NullFxCrc32            | 10        |     7.404 ns |   4.7140 ns |  0.2584 ns |
| DataHashFunctionCrc8   | 10        |    42.335 ns |   4.2144 ns |  0.2310 ns |
| DataHashFunctionCrc16  | 10        |    62.463 ns |  43.1410 ns |  2.3647 ns |
| DataHashFunctionCrc32  | 10        |    65.348 ns |  18.6039 ns |  1.0197 ns |
| SystemIoHashingCrc32   | 10        |     8.235 ns |   0.9175 ns |  0.0503 ns |
| Crc32NetCrc32          | 10        |     5.240 ns |   0.7573 ns |  0.0415 ns |
| NullFxCrc32C           | 10        |     7.553 ns |   7.1869 ns |  0.3939 ns |
| DataHashFunctionCrc32C | 10        |    64.087 ns |   2.2863 ns |  0.1253 ns |
| Crc32NetCrc32C         | 10        |     1.744 ns |   1.0228 ns |  0.0561 ns |
| NullFxCrc64            | 10        |     7.414 ns |   7.8298 ns |  0.4292 ns |
| DataHashFunctionCrc64  | 10        |    43.574 ns |   6.7975 ns |  0.3726 ns |
| SystemIoHashingCrc64   | 10        |     8.103 ns |   1.7886 ns |  0.0980 ns |
| NullFxCrc16MassaK      | 10        |     6.513 ns |   3.2514 ns |  0.1782 ns |
| **NullFxCrc8**             | **100**       |    **49.231 ns** |  **30.3012 ns** |  **1.6609 ns** |
| NullFxCrc16            | 100       |    49.380 ns |  15.2439 ns |  0.8356 ns |
| NullFxCrc32            | 100       |    47.408 ns |  11.7346 ns |  0.6432 ns |
| DataHashFunctionCrc8   | 100       |   241.241 ns |  34.1286 ns |  1.8707 ns |
| DataHashFunctionCrc16  | 100       |   363.126 ns |  30.3672 ns |  1.6645 ns |
| DataHashFunctionCrc32  | 100       |   389.882 ns | 480.3517 ns | 26.3297 ns |
| SystemIoHashingCrc32   | 100       |    10.844 ns |   1.1831 ns |  0.0648 ns |
| Crc32NetCrc32          | 100       |     8.434 ns |   0.3400 ns |  0.0186 ns |
| NullFxCrc32C           | 100       |    49.782 ns |  13.4332 ns |  0.7363 ns |
| DataHashFunctionCrc32C | 100       |   367.882 ns |  67.9483 ns |  3.7245 ns |
| Crc32NetCrc32C         | 100       |     5.734 ns |   0.4711 ns |  0.0258 ns |
| NullFxCrc64            | 100       |    53.058 ns |  15.4835 ns |  0.8487 ns |
| DataHashFunctionCrc64  | 100       |   243.006 ns |  12.4981 ns |  0.6851 ns |
| SystemIoHashingCrc64   | 100       |    10.515 ns |   3.2142 ns |  0.1762 ns |
| NullFxCrc16MassaK      | 100       |    51.496 ns |   4.2006 ns |  0.2303 ns |
| **NullFxCrc8**             | **1000**      |   **523.292 ns** |  **61.8612 ns** |  **3.3908 ns** |
| NullFxCrc16            | 1000      |   491.920 ns |  64.8804 ns |  3.5563 ns |
| NullFxCrc32            | 1000      |   504.357 ns | 244.5160 ns | 13.4027 ns |
| DataHashFunctionCrc8   | 1000      | 2,211.231 ns | 168.7053 ns |  9.2473 ns |
| DataHashFunctionCrc16  | 1000      | 3,436.690 ns | 937.8586 ns | 51.4072 ns |
| DataHashFunctionCrc32  | 1000      | 3,422.574 ns | 186.1896 ns | 10.2057 ns |
| SystemIoHashingCrc32   | 1000      |    67.414 ns |  40.4723 ns |  2.2184 ns |
| Crc32NetCrc32          | 1000      |    63.423 ns |   9.1970 ns |  0.5041 ns |
| NullFxCrc32C           | 1000      |   481.671 ns |  80.7925 ns |  4.4285 ns |
| DataHashFunctionCrc32C | 1000      | 3,419.834 ns | 594.8965 ns | 32.6083 ns |
| Crc32NetCrc32C         | 1000      |    63.873 ns |   8.2164 ns |  0.4504 ns |
| NullFxCrc64            | 1000      |   534.611 ns | 327.9056 ns | 17.9736 ns |
| DataHashFunctionCrc64  | 1000      | 2,219.320 ns | 263.1521 ns | 14.4243 ns |
| SystemIoHashingCrc64   | 1000      |    67.863 ns |  29.3969 ns |  1.6113 ns |
| NullFxCrc16MassaK      | 1000      |   526.889 ns | 263.5753 ns | 14.4475 ns |
