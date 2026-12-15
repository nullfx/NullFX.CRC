//
// AlgorithmBenchmark.cs
//
// Author:
//       steve whitley <steve@nullfx.com>
//
// Copyright (c) 2026
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.


#nullable enable

using System;
using System.Collections.Generic;
using System.Data.HashFunction.CRC;
using System.IO.Hashing;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Filters;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace NullFX.CRC.Benchmarks {
    /// <summary>
    /// Computes the CRC of a 1 KiB buffer with every algorithm NullFX.CRC implements (the baseline), and with
    /// each comparison library that implements the same algorithm:
    /// <list type="bullet">
    /// <item><description>System.IO.Hashing (Microsoft): any 32 or 64 bit algorithm whose input and output reflection match.</description></item>
    /// <item><description>System.Data.HashFunction.CRC: any algorithm in the standard CRC model (everything except Massa-K).</description></item>
    /// <item><description>Crc32.NET: CRC-32/ISO-HDLC and CRC-32/ISCSI (CRC-32C).</description></item>
    /// </list>
    /// A library that does not implement an algorithm is filtered out, so each algorithm's group in the results
    /// only has rows for the libraries that implement it.
    /// </summary>
    [Config ( typeof ( AlgorithmBenchmarkConfig ) )]
    [IterationTime ( 100 )]
    public class AlgorithmBenchmark {
        public const int BufferSize = 1024;

        byte[] data = Array.Empty<byte> ( );
        readonly Dictionary<string, Func<byte[], ulong>> libraries = new Dictionary<string, Func<byte[], ulong>> ( );

        [ParamsSource ( nameof ( Algorithms ) )]
        public AlgorithmBenchmarkCase Algorithm { get; set; } = null!;

        public static IEnumerable<AlgorithmBenchmarkCase> Algorithms ( ) => AlgorithmBenchmarkCases.All ( );

        [GlobalSetup]
        public void Setup ( ) {
            data = new byte[BufferSize];
            new Random ( HashGenerationBenchmark.Seed ).NextBytes ( data );
            var expected = Algorithm.NullFx ( data );
            libraries.Clear ( );
            foreach ( var library in ComparisonLibraries.Names ) {
                var compute = ComparisonLibraries.Create ( library, Algorithm );
                if ( compute == null ) { continue; }
                // Never time a library that is configured to compute something else.
                var actual = compute ( data );
                if ( actual != expected ) {
                    throw new InvalidOperationException ( $"{library} computed 0x{actual:X} for {Algorithm}; NullFX.CRC computed 0x{expected:X}." );
                }
                libraries[library] = compute;
            }
        }

        [Benchmark ( Baseline = true )]
        public ulong NullFxCrc ( ) => Algorithm.NullFx ( data );

        [Benchmark]
        public ulong SystemIoHashing ( ) => libraries[nameof ( SystemIoHashing )] ( data );

        [Benchmark]
        public ulong DataHashFunction ( ) => libraries[nameof ( DataHashFunction )] ( data );

        [Benchmark]
        public ulong Crc32Net ( ) => libraries[nameof ( Crc32Net )] ( data );
    }

    /// <summary>
    /// The libraries NullFX.CRC is compared with. Each benchmark method of <see cref="AlgorithmBenchmark"/> other than
    /// the baseline is named after one of them.
    /// </summary>
    public static class ComparisonLibraries {
        public static readonly string[] Names = { nameof ( AlgorithmBenchmark.SystemIoHashing ), nameof ( AlgorithmBenchmark.DataHashFunction ), nameof ( AlgorithmBenchmark.Crc32Net ) };

        /// <summary>Whether <paramref name="library"/> implements <paramref name="a"/>.</summary>
        public static bool Supports ( string library, AlgorithmBenchmarkCase a ) {
            switch ( library ) {
                case nameof ( AlgorithmBenchmark.SystemIoHashing ): return a.StandardModel && ( a.Width == 32 || a.Width == 64 ) && a.ReflectIn == a.ReflectOut;
                case nameof ( AlgorithmBenchmark.DataHashFunction ): return a.StandardModel;
                case nameof ( AlgorithmBenchmark.Crc32Net ): return a.Algorithm == "CRC-32/ISO-HDLC" || a.Algorithm == "CRC-32/ISCSI";
                default: return false;
            }
        }

        /// <summary>Creates <paramref name="library"/>'s implementation of <paramref name="a"/>, or returns null if it has none.</summary>
        public static Func<byte[], ulong>? Create ( string library, AlgorithmBenchmarkCase a ) {
            if ( !Supports ( library, a ) ) { return null; }
            switch ( library ) {
                case nameof ( AlgorithmBenchmark.SystemIoHashing ):
                    if ( a.Width == 32 ) {
                        var p32 = Crc32ParameterSet.Create ( ( uint )a.Polynomial, ( uint )a.InitialValue, ( uint )a.XorOut, a.ReflectIn );
                        return data => System.IO.Hashing.Crc32.HashToUInt32 ( p32, data );
                    }
                    var p64 = Crc64ParameterSet.Create ( a.Polynomial, a.InitialValue, a.XorOut, a.ReflectIn );
                    return data => System.IO.Hashing.Crc64.HashToUInt64 ( p64, data );
                case nameof ( AlgorithmBenchmark.DataHashFunction ):
                    var crc = CRCFactory.Instance.Create ( new CRCConfig {
                        HashSizeInBits = a.Width, Polynomial = a.Polynomial, InitialValue = a.InitialValue,
                        ReflectIn = a.ReflectIn, ReflectOut = a.ReflectOut, XOrOut = a.XorOut,
                    } );
                    return data => {
                        // the hash is returned as little-endian bytes
                        var hash = crc.ComputeHash ( data ).Hash;
                        ulong value = 0;
                        for ( int i = hash.Length - 1; i >= 0; i-- ) { value = ( value << 8 ) | hash[i]; }
                        return value;
                    };
                case nameof ( AlgorithmBenchmark.Crc32Net ):
                    if ( a.Algorithm == "CRC-32/ISCSI" ) { return data => Force.Crc32.Crc32CAlgorithm.Compute ( data ); }
                    return data => Force.Crc32.Crc32Algorithm.Compute ( data );
                default:
                    return null;
            }
        }
    }

    /// <summary>
    /// Shows algorithm names in full (the default truncates parameter values to 20 characters), and leaves out
    /// libraries that do not implement an algorithm.
    /// </summary>
    public class AlgorithmBenchmarkConfig : ManualConfig {
        public AlgorithmBenchmarkConfig ( ) {
            SummaryStyle = SummaryStyle.Default.WithMaxParameterColumnWidth ( 40 );
            AddFilter ( new SimpleFilter ( IsImplemented ) );
        }

        static bool IsImplemented ( BenchmarkCase benchmark ) {
            var method = benchmark.Descriptor.WorkloadMethod.Name;
            if ( method == nameof ( AlgorithmBenchmark.NullFxCrc ) ) { return true; }
            return benchmark.Parameters[nameof ( AlgorithmBenchmark.Algorithm )] is AlgorithmBenchmarkCase a && ComparisonLibraries.Supports ( method, a );
        }
    }

    /// <summary>
    /// One algorithm: its parameters and the NullFX.CRC class that computes it. Shown by name, and ordered as
    /// in the algorithm list (by width) rather than alphabetically.
    /// </summary>
    public sealed class AlgorithmBenchmarkCase : IComparable<AlgorithmBenchmarkCase>, IComparable {
        public AlgorithmBenchmarkCase ( string algorithm, int width, ulong polynomial, ulong initialValue, bool reflectIn, bool reflectOut, ulong xorOut, bool standardModel, Func<byte[], ulong> nullFx ) {
            Algorithm = algorithm;
            Width = width;
            Polynomial = polynomial;
            InitialValue = initialValue;
            ReflectIn = reflectIn;
            ReflectOut = reflectOut;
            XorOut = xorOut;
            StandardModel = standardModel;
            NullFx = nullFx;
        }

        public string Algorithm { get; }
        public int Width { get; }
        public ulong Polynomial { get; }
        public ulong InitialValue { get; }
        public bool ReflectIn { get; }
        public bool ReflectOut { get; }
        public ulong XorOut { get; }
        /// <summary>False for algorithms outside the standard CRC model (Massa-K), which other libraries cannot be configured for.</summary>
        public bool StandardModel { get; }
        public Func<byte[], ulong> NullFx { get; }
        internal int Order { get; set; }

        public int CompareTo ( AlgorithmBenchmarkCase? other ) => Order.CompareTo ( other?.Order ?? int.MaxValue );

        int IComparable.CompareTo ( object? obj ) => CompareTo ( obj as AlgorithmBenchmarkCase );

        public override string ToString ( ) => Algorithm;
    }

    public static partial class AlgorithmBenchmarkCases {
        public static IEnumerable<AlgorithmBenchmarkCase> All ( ) {
            int order = 0;
            foreach ( var c in Generated ( ) ) {
                c.Order = order++;
                yield return c;
            }
        }
    }
}
