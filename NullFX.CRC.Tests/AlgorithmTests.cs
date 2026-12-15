//
// AlgorithmTests.cs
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
using System.Data.HashFunction.CRC;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace NullFX.CRC.Tests {
    /// <summary>
    /// Tests run against every algorithm in <see cref="AlgorithmCatalog"/>.
    /// </summary>
    public class AlgorithmTests {
        // Lengths around the 8-byte slicing boundary, plus larger buffers.
        static readonly int[] Lengths = Enumerable.Range ( 0, 34 ).Concat ( new[] { 63, 64, 65, 255, 256, 1000, 4099 } ).ToArray ( );

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void CheckValueMatchesCatalogue ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            a.Format ( a.ComputeParams ( AlgorithmCatalog.CheckInput ) ).Should ( ).Be ( a.Format ( a.Check ) );
            a.Format ( a.ComputeRange ( AlgorithmCatalog.CheckInput, 0, 9 ) ).Should ( ).Be ( a.Format ( a.Check ) );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void ReferenceImplementationReproducesCheckValue ( string name ) {
            // Guards the test oracle itself: the simple bitwise implementation must agree with the catalogue.
            var a = AlgorithmCatalog.Get ( name );
            a.Format ( ReferenceCrc.Compute ( a, AlgorithmCatalog.CheckInput, 0, 9 ) ).Should ( ).Be ( a.Format ( a.Check ) );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void FullBufferAndSubsetsMatchKnownValues ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var buffer = AlgorithmCatalog.TestBuffer;
            for ( int r = 0; r < AlgorithmCatalog.KnownRanges.Length; r++ ) {
                var (start, length) = AlgorithmCatalog.KnownRanges[r];
                a.Format ( a.ComputeRange ( buffer, start, length ) ).Should ( ).Be ( a.Format ( a.KnownValues[r] ), $"bytes {start}..{start + length}" );
            }
            a.Format ( a.ComputeParams ( buffer ) ).Should ( ).Be ( a.Format ( a.KnownValues[0] ), "the params overload over the full buffer" );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void MatchesReferenceForManyLengthsAndOffsets ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var random = new Random ( 1337 );
            var buffer = new byte[5000];
            random.NextBytes ( buffer );
            foreach ( var length in Lengths ) {
                foreach ( var start in new[] { 0, 1, 7, buffer.Length - length } ) {
                    var expected = ReferenceCrc.Compute ( a, buffer, start, length );
                    a.Format ( a.ComputeRange ( buffer, start, length ) ).Should ( ).Be ( a.Format ( expected ), $"start {start}, length {length}" );
                }
            }
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void ParamsOverloadMatchesRangeOverload ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var random = new Random ( 42 );
            foreach ( var length in Lengths ) {
                var bytes = new byte[length];
                random.NextBytes ( bytes );
                a.ComputeParams ( bytes ).Should ( ).Be ( a.ComputeRange ( bytes, 0, length ), $"length {length}" );
            }
            a.ComputeParams ( new byte[] { 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39 } ).Should ( ).Be ( a.Check );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void EmptyInputReturnsCrcOfEmptyMessage ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var expected = ReferenceCrc.Compute ( a, Array.Empty<byte> ( ), 0, 0 );
            a.ComputeParams ( Array.Empty<byte> ( ) ).Should ( ).Be ( expected );
            a.ComputeRange ( new byte[] { 1, 2, 3 }, 3, 0 ).Should ( ).Be ( expected, "an empty range at the end of the buffer" );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void InitialValueOverloadMatchesReference ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var random = new Random ( 7 );
            var buffer = new byte[300];
            random.NextBytes ( buffer );
            var initialValues = new[] { a.InitialValue, 0UL, a.Mask, 0x5A5A5A5A5A5A5A5AUL & a.Mask, ( ulong )random.Next ( ) & a.Mask };
            foreach ( var init in initialValues ) {
                foreach ( var length in new[] { 0, 1, 2, 3, 9, 17, 300 } ) {
                    var expected = ReferenceCrc.Compute ( a, buffer, 0, length, init );
                    a.Format ( a.ComputeRangeWithInitialValue ( buffer, 0, length, init ) ).Should ( ).Be ( a.Format ( expected ), $"initial value {a.Format ( init )}, length {length}" );
                }
            }
            a.ComputeRangeWithInitialValue ( AlgorithmCatalog.CheckInput, 0, 9, a.InitialValue ).Should ( ).Be ( a.Check, "the algorithm's own initial value gives the check value" );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void PublicConstantsMatchCatalogue ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            a.Format ( a.DeclaredPolynomial ).Should ( ).Be ( a.Format ( a.Polynomial ) );
            a.Format ( a.DeclaredInitialValue ).Should ( ).Be ( a.Format ( a.InitialValue ) );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void RelatedInitialValueConstantsComputeTheRelatedAlgorithm ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            foreach ( var (relatedName, value) in a.RelatedInitialValues ) {
                var related = AlgorithmCatalog.Get ( relatedName );
                a.Format ( value ).Should ( ).Be ( a.Format ( related.InitialValue ), $"the constant for {relatedName}" );
                a.Format ( a.ComputeRangeWithInitialValue ( AlgorithmCatalog.CheckInput, 0, 9, value ) ).Should ( ).Be ( a.Format ( related.Check ), $"{name} started from the {relatedName} initial value" );
            }
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void ResultFitsInWidth ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var random = new Random ( 99 );
            var buffer = new byte[64];
            for ( int i = 0; i < 50; i++ ) {
                random.NextBytes ( buffer );
                ( a.ComputeRange ( buffer, 0, buffer.Length ) & ~a.Mask ).Should ( ).Be ( 0UL );
            }
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.FacadeNames ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void FacadeMatchesAlgorithmClass ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var random = new Random ( 3 );
            var buffer = new byte[200];
            random.NextBytes ( buffer );
            a.FacadeArray! ( buffer ).Should ( ).Be ( a.ComputeParams ( buffer ) );
            a.FacadeArray ( AlgorithmCatalog.CheckInput ).Should ( ).Be ( a.Check );
            a.FacadeRange! ( buffer, 13, 101 ).Should ( ).Be ( a.ComputeRange ( buffer, 13, 101 ) );
            a.FacadeRangeWithInitialValue! ( buffer, 5, 77, 0x1234567 & a.Mask ).Should ( ).Be ( a.ComputeRangeWithInitialValue ( buffer, 5, 77, 0x1234567 & a.Mask ) );
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.StandardNames ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void MatchesSystemDataHashFunction ( string name ) {
            // An independent third-party implementation, configured with the catalogue parameters.
            var a = AlgorithmCatalog.Get ( name );
            var crc = CRCFactory.Instance.Create ( new CRCConfig {
                HashSizeInBits = a.Width, Polynomial = a.Polynomial, InitialValue = a.InitialValue,
                ReflectIn = a.ReflectIn, ReflectOut = a.ReflectOut, XOrOut = a.XorOut,
            } );
            var random = new Random ( 2024 );
            foreach ( var length in new[] { 1, 5, 8, 15, 16, 31, 100, 1024 } ) {
                var bytes = new byte[length];
                random.NextBytes ( bytes );
                var hash = crc.ComputeHash ( bytes ).Hash;
                ulong expected = 0;
                for ( int i = hash.Length - 1; i >= 0; i-- ) { expected = ( expected << 8 ) | hash[i]; }
                a.Format ( a.ComputeParams ( bytes ) ).Should ( ).Be ( a.Format ( expected ), $"length {length}" );
            }
        }

        [Theory]
        [MemberData ( nameof ( AlgorithmCatalog.Names ), MemberType = typeof ( AlgorithmCatalog ) )]
        public void InvalidArgumentsThrow ( string name ) {
            var a = AlgorithmCatalog.Get ( name );
            var bytes = new byte[10];
            a.Invoking ( x => x.ComputeParams ( null! ) ).Should ( ).Throw<ArgumentNullException> ( );
            a.Invoking ( x => x.ComputeRange ( null!, 0, 0 ) ).Should ( ).Throw<ArgumentNullException> ( );
            a.Invoking ( x => x.ComputeRange ( bytes, -1, 2 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "start" );
            a.Invoking ( x => x.ComputeRange ( bytes, 11, 0 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "start" );
            a.Invoking ( x => x.ComputeRange ( bytes, 0, -1 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "length" );
            a.Invoking ( x => x.ComputeRange ( bytes, 0, 11 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "length" );
            a.Invoking ( x => x.ComputeRange ( bytes, 5, 6 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "length" );
            a.Invoking ( x => x.ComputeRange ( bytes, 9, int.MaxValue ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "length" );
            a.Invoking ( x => x.ComputeRangeWithInitialValue ( bytes, 0, 11, 0 ) ).Should ( ).Throw<ArgumentOutOfRangeException> ( );
            a.Invoking ( x => x.ComputeRange ( bytes, 10, 0 ) ).Should ( ).NotThrow ( );
        }
    }
}
