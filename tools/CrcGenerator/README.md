# CrcGenerator

Writes the NullFX.CRC algorithm classes from the definitions in [Algorithms.cs](Algorithms.cs):

- `NullFX.CRC/Algorithms/CrcNN/CrcNN*.cs`: one static class per algorithm, with its pre-computed tables and constants
- `NullFX.CRC/Algorithms/CrcNN/CrcNNAlgorithm.cs`: the enum for every width with more than one algorithm
- `NullFX.CRC/CrcNN.cs`: the facade for every width with more than one algorithm
- `wiki/Home.md`: the wiki's Home page, including the Supported Algorithms section (publish it with `wiki/publish-wiki.sh`)
- `NullFX.CRC.Tests/Generated/AlgorithmCatalog.cs`: test data, including known values from System.Data.HashFunction.CRC
- `NullFX.CRC.Benchmarks/Generated/AlgorithmBenchmarkCases.cs`: the benchmark cases

Run it from the repository root after changing `Algorithms.cs` (or the generator), then commit the regenerated files:

```sh
dotnet run --project tools/CrcGenerator
```

Before it writes anything, the generator checks every definition: a bit-at-a-time implementation of the
catalogue model and System.Data.HashFunction.CRC must both reproduce the catalogue's check value.

To add an algorithm, add its RevEng catalogue parameters to `Algorithms.All`. The member name becomes the
`CrcNNAlgorithm` value and the class name (`Crc` + width + member).
