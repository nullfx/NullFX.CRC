//
// AlgorithmCatalog.cs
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


using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NullFX.CRC.Tests {
    /// <summary>
    /// Every algorithm NullFX.CRC implements. The entries are generated (Generated/AlgorithmCatalog.cs).
    /// </summary>
    public static partial class AlgorithmCatalog {
        /// <summary>The buffer the original NullFX.CRC tests used.</summary>
        public static readonly byte[] TestBuffer = Encoding.ASCII.GetBytes ( "It is a mistake to think you can solve any major problems just with potatoes" );

        /// <summary>The (start, length) ranges of <see cref="TestBuffer"/> that KnownValues cover: all bytes, then bytes 3-14, 9-14 and 70-76.</summary>
        public static readonly (int Start, int Length)[] KnownRanges = { ( 0, 76 ), ( 3, 11 ), ( 9, 5 ), ( 70, 6 ) };

        /// <summary>The standard CRC check input.</summary>
        public static readonly byte[] CheckInput = Encoding.ASCII.GetBytes ( "123456789" );

        public static readonly IReadOnlyList<CrcAlgorithmInfo> All = Create ( );

        static readonly Dictionary<string, CrcAlgorithmInfo> byName = All.ToDictionary ( a => a.Name );

        public static CrcAlgorithmInfo Get ( string name ) => byName[name];

        /// <summary>Theory data: one row per algorithm name.</summary>
        public static IEnumerable<object[]> Names ( ) => All.Select ( a => new object[] { a.Name } );

        /// <summary>Theory data: algorithms whose width has a facade.</summary>
        public static IEnumerable<object[]> FacadeNames ( ) => All.Where ( a => a.FacadeRange != null ).Select ( a => new object[] { a.Name } );

        /// <summary>Theory data: algorithms that follow the standard catalogue model (everything except Massa-K).</summary>
        public static IEnumerable<object[]> StandardNames ( ) => All.Where ( a => !a.IsMassaK ).Select ( a => new object[] { a.Name } );
    }
}
