//
// CrcAlgorithmInfo.cs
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

namespace NullFX.CRC.Tests {
    /// <summary>
    /// One algorithm's catalogue parameters, plus delegates for each way NullFX.CRC can compute it.
    /// All values are widened to ulong so every width can share the same tests.
    /// </summary>
    public sealed class CrcAlgorithmInfo {
        public string Name { get; set; } = "";
        public string ClassName { get; set; } = "";
        public int Width { get; set; }
        public ulong Polynomial { get; set; }
        public ulong InitialValue { get; set; }
        public bool ReflectIn { get; set; }
        public bool ReflectOut { get; set; }
        public ulong XorOut { get; set; }
        /// <summary>The CRC of the ASCII string "123456789".</summary>
        public ulong Check { get; set; }
        /// <summary>True when the parameters and check value come from the RevEng CRC catalogue.</summary>
        public bool Catalogued { get; set; }
        public bool IsMassaK { get; set; }
        /// <summary>Known CRCs of <see cref="AlgorithmCatalog.TestBuffer"/> over <see cref="AlgorithmCatalog.KnownRanges"/>.</summary>
        public ulong[] KnownValues { get; set; } = Array.Empty<ulong> ( );

        /// <summary>The algorithm class's public Polynomial constant.</summary>
        public ulong DeclaredPolynomial { get; set; }
        /// <summary>The algorithm class's public InitialValue constant.</summary>
        public ulong DeclaredInitialValue { get; set; }
        /// <summary>
        /// The class's InitialValue{Sibling} constants: the initial values of algorithms that differ from this one only in
        /// their initial value, with the name of each of those algorithms.
        /// </summary>
        public (string Name, ulong Value)[] RelatedInitialValues { get; set; } = Array.Empty<(string, ulong)> ( );

        public Func<byte[], ulong> ComputeParams { get; set; } = null!;
        public Func<byte[], int, int, ulong> ComputeRange { get; set; } = null!;
        public Func<byte[], int, int, ulong, ulong> ComputeRangeWithInitialValue { get; set; } = null!;

        /// <summary>Null when the algorithm's width has no facade (it is the only algorithm of its width).</summary>
        public Func<byte[], ulong>? FacadeArray { get; set; }
        public Func<byte[], int, int, ulong>? FacadeRange { get; set; }
        public Func<byte[], int, int, ulong, ulong>? FacadeRangeWithInitialValue { get; set; }

        public ulong Mask => Width == 64 ? ulong.MaxValue : ( 1UL << Width ) - 1;

        public string Format ( ulong value ) => "0x" + value.ToString ( "X" + ( ( Width + 3 ) / 4 ) );

        public override string ToString ( ) => Name;
    }
}
