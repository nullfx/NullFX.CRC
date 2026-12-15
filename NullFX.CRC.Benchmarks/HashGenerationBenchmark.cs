//
// HashGenerationBenchmark.cs
//
// Author:
//       steve whitley <steve@nullfx.com>
//
// Copyright (c) 2017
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


using System;
using System.Data.HashFunction.CRC;
using BenchmarkDotNet.Attributes;

namespace NullFX.CRC.Benchmarks
{
	/// <summary>
	/// The original NullFX.CRC benchmark: CRC-8, CRC-16 and CRC-32 over 10, 100 and 1000 bytes, plus
	/// CRC-32C, CRC-64 and Massa-K, compared with other .NET CRC libraries computing the same algorithms.
	/// </summary>
	public class HashGenerationBenchmark
	{
		public const int Seed = 1337;
		
		[Params(10, 100, 1000)]
		public int ArraySize { get; set; }

		private byte[] data;

		private ICRC crc8Provider;
		private ICRC crc16Provider;
		private ICRC crc32Provider;
		private ICRC crc32cProvider;
		private ICRC crc64Provider;

		[GlobalSetup]
		public void PrepareBenchmark()
		{
			data = new byte[ArraySize];
			Random rnd = new Random(Seed);
			rnd.NextBytes(data);
			
			// The same algorithms NullFX.CRC computes below: CRC-8/DVB-S2, CRC-16/ARC and CRC-32/ISO-HDLC.
			crc8Provider = CRCFactory.Instance.Create(CRCConfig.CRC8_DVBS2);
			crc16Provider = CRCFactory.Instance.Create(CRCConfig.ARC);
			crc32Provider = CRCFactory.Instance.Create(CRCConfig.CRC32);
			crc32cProvider = CRCFactory.Instance.Create(CRCConfig.CRC32C);
			crc64Provider = CRCFactory.Instance.Create(CRCConfig.CRC64);
		}
		
		[Benchmark]
		public byte NullFxCrc8()
		{
			var hash = NullFX.CRC.Crc8.ComputeChecksum(data, 0, ArraySize);
			return hash;
		}

		[Benchmark]
		public ushort NullFxCrc16()
		{
			var hash = NullFX.CRC.Crc16.ComputeChecksum(Crc16Algorithm.Arc, data, 0, ArraySize);
			return hash;
		}
		
		[Benchmark]
		public uint NullFxCrc32()
		{
			var hash = NullFX.CRC.Crc32.ComputeChecksum(data, 0, ArraySize);
			return hash;
		}

		[Benchmark]
		public byte[] DataHashFunctionCrc8()
		{
			var hash = crc8Provider.ComputeHash(data);
			return hash.Hash;
		}
		
		[Benchmark]
		public byte[] DataHashFunctionCrc16()
		{
			var hash = crc16Provider.ComputeHash(data);
			return hash.Hash;
		}
		
		[Benchmark]
		public byte[] DataHashFunctionCrc32()
		{
			var hash = crc32Provider.ComputeHash(data);
			return hash.Hash;
		}

		[Benchmark]
		public uint SystemIoHashingCrc32()
		{
			return System.IO.Hashing.Crc32.HashToUInt32(data);
		}

		[Benchmark]
		public uint Crc32NetCrc32()
		{
			return Force.Crc32.Crc32Algorithm.Compute(data);
		}

		// CRC-32C (CRC-32/ISCSI)
		[Benchmark]
		public uint NullFxCrc32C()
		{
			return Crc32Iscsi.ComputeChecksum(data, 0, ArraySize);
		}

		[Benchmark]
		public byte[] DataHashFunctionCrc32C()
		{
			return crc32cProvider.ComputeHash(data).Hash;
		}

		[Benchmark]
		public uint Crc32NetCrc32C()
		{
			return Force.Crc32.Crc32CAlgorithm.Compute(data);
		}

		// CRC-64/ECMA-182
		[Benchmark]
		public ulong NullFxCrc64()
		{
			return Crc64Ecma182.ComputeChecksum(data, 0, ArraySize);
		}

		[Benchmark]
		public byte[] DataHashFunctionCrc64()
		{
			return crc64Provider.ComputeHash(data).Hash;
		}

		[Benchmark]
		public ulong SystemIoHashingCrc64()
		{
			return System.IO.Hashing.Crc64.HashToUInt64(data);
		}

		// CRC-16/MASSA-K: no other library implements it
		[Benchmark]
		public ushort NullFxCrc16MassaK()
		{
			return Crc16MassaK.ComputeChecksum(data, 0, ArraySize);
		}
	}
}
