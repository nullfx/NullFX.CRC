//
// ApiTests.cs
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


using System;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace NullFX.CRC.Tests {
    /// <summary>
    /// Tests of the facades, the 1.x API surface and the Massa-K device examples.
    /// </summary>
    public class ApiTests {
        static readonly byte[] CheckInput = AlgorithmCatalog.CheckInput;

        [Fact]
        public void Crc8DefaultIsDvbS2 ( ) {
            Crc8.ComputeChecksum ( CheckInput ).Should ( ).Be ( Crc8DvbS2.ComputeChecksum ( CheckInput ) ).And.Be ( 0xBC );
            Crc8.ComputeChecksum ( CheckInput, 2, 5 ).Should ( ).Be ( Crc8DvbS2.ComputeChecksum ( CheckInput, 2, 5 ) );
            Crc8.ComputeChecksum ( CheckInput, 2, 5, 0x42 ).Should ( ).Be ( Crc8DvbS2.ComputeChecksum ( CheckInput, 2, 5, 0x42 ) );
            Crc8.ComputeChecksum ( Crc8Algorithm.DvbS2, CheckInput ).Should ( ).Be ( 0xBC );
        }

        [Fact]
        public void Crc32DefaultIsIsoHdlc ( ) {
            Crc32.ComputeChecksum ( CheckInput ).Should ( ).Be ( Crc32IsoHdlc.ComputeChecksum ( CheckInput ) ).And.Be ( 0xCBF43926 );
            Crc32.ComputeChecksum ( CheckInput, 2, 5 ).Should ( ).Be ( Crc32IsoHdlc.ComputeChecksum ( CheckInput, 2, 5 ) );
            Crc32.ComputeChecksum ( Crc32Algorithm.IsoHdlc, CheckInput ).Should ( ).Be ( 0xCBF43926 );
            Crc32.ComputeChecksum ( Crc32Algorithm.Iscsi, CheckInput ).Should ( ).Be ( 0xE3069283 );
        }

        [Fact]
        public void ParamsOverloadsStillAcceptLiteralBytesStartingWithZero ( ) {
            // A params enum overload would make these calls ambiguous; they must keep compiling and computing the default CRC.
            Crc8.ComputeChecksum ( 0, 1, 2 ).Should ( ).Be ( Crc8DvbS2.ComputeChecksum ( new byte[] { 0, 1, 2 } ) );
            Crc32.ComputeChecksum ( 0, 1, 2 ).Should ( ).Be ( Crc32IsoHdlc.ComputeChecksum ( new byte[] { 0, 1, 2 } ) );
        }

        [Fact]
        public void ReadmeExamplesProduceDocumentedOutput ( ) {
            Crc32.ComputeChecksum ( System.Text.Encoding.UTF8.GetBytes ( "I am string content" ) ).Should ( ).Be ( 0x3AD00FD2 );
            Crc32.ComputeChecksum ( BitConverter.GetBytes ( 0xDEADBEEF ) ).Should ( ).Be ( 0x1A5A601F );
            Crc32.ComputeChecksum ( 0x01, 0x02, 0x03, 0x04 ).Should ( ).Be ( 0xB63CFBCD );
            Crc32.ComputeChecksum ( new byte[] { 0xFE, 0x2C, 0xED, 0x4B, 0x88, 0x31, 0x07, 0xBE }, 2, 4 ).Should ( ).Be ( 0xDB1A36A1 );

            // "Choosing an algorithm"
            Crc16Modbus.ComputeChecksum ( CheckInput ).Should ( ).Be ( 0x4B37 );
            Crc32Iscsi.ComputeChecksum ( CheckInput ).Should ( ).Be ( 0xE3069283 );
            Crc64Xz.ComputeChecksum ( CheckInput ).Should ( ).Be ( 0x995DC9BBDF1939FA );
            Crc16.ComputeChecksum ( Crc16Algorithm.Kermit, CheckInput ).Should ( ).Be ( 0x2189 );
            Crc8.ComputeChecksum ( Crc8Algorithm.MaximDow, CheckInput ).Should ( ).Be ( 0xA1 );
            Crc16Modbus.ComputeChecksum ( CheckInput, 2, 4 ).Should ( ).Be ( Crc16Modbus.ComputeChecksum ( 0x33, 0x34, 0x35, 0x36 ) );

            // "API Information": related initial values
            Crc16Xmodem.ComputeChecksum ( CheckInput, 0, CheckInput.Length, Crc16Xmodem.InitialValueIbm3740 ).Should ( ).Be ( Crc16Ibm3740.ComputeChecksum ( CheckInput ) );
            Crc16.ComputeChecksum ( Crc16Algorithm.Ccitt, CheckInput, 0, CheckInput.Length, Crc16Xmodem.InitialValueSpiFujitsu ).Should ( ).Be ( Crc16SpiFujitsu.ComputeChecksum ( CheckInput ) );
        }

#pragma warning disable CS0618 // CcittInitialValue0xFFFF and CcittInitialValue0x1D0F are obsolete but must keep working
        [Theory]
        [InlineData ( Crc16Algorithm.Standard, Crc16Algorithm.Arc )]
        [InlineData ( Crc16Algorithm.Ccitt, Crc16Algorithm.Xmodem )]
        [InlineData ( Crc16Algorithm.CcittKermit, Crc16Algorithm.Kermit )]
        [InlineData ( Crc16Algorithm.CcittInitialValue0xFFFF, Crc16Algorithm.Ibm3740 )]
        [InlineData ( Crc16Algorithm.CcittInitialValue0x1D0F, Crc16Algorithm.SpiFujitsu )]
        public void LegacyCrc16NamesAliasCatalogueNames ( Crc16Algorithm legacy, Crc16Algorithm current ) {
            legacy.Should ( ).Be ( current );
            Crc16.ComputeChecksum ( legacy, CheckInput ).Should ( ).Be ( Crc16.ComputeChecksum ( current, CheckInput ) );
        }

        [Fact]
        public void Crc16AlgorithmKeepsItsVersion1Values ( ) {
            ( ( int )Crc16Algorithm.Standard ).Should ( ).Be ( 0 );
            ( ( int )Crc16Algorithm.Ccitt ).Should ( ).Be ( 1 );
            ( ( int )Crc16Algorithm.CcittKermit ).Should ( ).Be ( 2 );
            ( ( int )Crc16Algorithm.CcittInitialValue0xFFFF ).Should ( ).Be ( 3 );
            ( ( int )Crc16Algorithm.CcittInitialValue0x1D0F ).Should ( ).Be ( 4 );
            ( ( int )Crc16Algorithm.Dnp ).Should ( ).Be ( 5 );
            ( ( int )Crc16Algorithm.Modbus ).Should ( ).Be ( 6 );
        }
#pragma warning restore CS0618

        [Fact]
        public void OnlyTheCcittInitialValueNamesAreObsolete ( ) {
            var obsolete = typeof ( Crc16Algorithm ).GetFields ( System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static )
                .Where ( f => f.IsDefined ( typeof ( ObsoleteAttribute ), false ) )
                .Select ( f => f.Name );
            obsolete.Should ( ).BeEquivalentTo ( "CcittInitialValue0xFFFF", "CcittInitialValue0x1D0F" );
        }

        [Fact]
        public void UnknownCrc16AlgorithmThrowsUnknownAlgorithmException ( ) {
            var unknown = ( Crc16Algorithm )12345;
            Action act = ( ) => Crc16.ComputeChecksum ( unknown, CheckInput );
            act.Should ( ).Throw<UnknownAlgorithmException> ( ).Which.Algorithm.Should ( ).Be ( unknown );
        }

        [Fact]
        public void UnknownAlgorithmOnOtherFacadesThrowsArgumentOutOfRange ( ) {
            Action crc8 = ( ) => Crc8.ComputeChecksum ( ( Crc8Algorithm )999, CheckInput );
            Action crc64 = ( ) => Crc64.ComputeChecksum ( ( Crc64Algorithm )999, CheckInput );
            crc8.Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "algorithm" );
            crc64.Should ( ).Throw<ArgumentOutOfRangeException> ( ).WithParameterName ( "algorithm" );
        }

        [Fact]
        public void EveryFacadeEnumValueIsHandled ( ) {
            foreach ( Crc16Algorithm a in Enum.GetValues ( typeof ( Crc16Algorithm ) ) ) { Crc16.ComputeChecksum ( a, CheckInput ); }
            foreach ( Crc8Algorithm a in Enum.GetValues ( typeof ( Crc8Algorithm ) ) ) { Crc8.ComputeChecksum ( a, CheckInput ); }
            foreach ( Crc32Algorithm a in Enum.GetValues ( typeof ( Crc32Algorithm ) ) ) { Crc32.ComputeChecksum ( a, CheckInput ); }
            foreach ( Crc64Algorithm a in Enum.GetValues ( typeof ( Crc64Algorithm ) ) ) { Crc64.ComputeChecksum ( a, CheckInput ); }
        }

        [Fact]
        public void EveryAlgorithmClassIsInTheTestCatalogue ( ) {
            var classes = typeof ( Crc16 ).Assembly.GetExportedTypes ( )
                .Where ( t => t.IsAbstract && t.IsSealed && t.GetField ( "Polynomial" ) != null )
                .Select ( t => t.Name );
            classes.Should ( ).BeEquivalentTo ( AlgorithmCatalog.All.Select ( a => a.ClassName ) );
        }

        [Fact]
        public void MassaKMatchesDeviceFrames ( ) {
            // From https://github.com/nullfx/NullFX.CRC/discussions/19: the CRC covers bytes [5 .. length - 2)
            // and is sent low byte first.
            var request = new byte[] { 0xF8, 0x55, 0xCE, 0x01, 0x00, 0x23, 0x23, 0x00 };
            var response = new byte[] { 0xF8, 0x55, 0xCE, 0x0D, 0x00, 0x24, 0x00, 0x00, 0x00, 0x00, 0x01, 0x01, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0xFC, 0x23 };
            foreach ( var frame in new[] { request, response } ) {
                var crc = Crc16MassaK.ComputeChecksum ( frame, 5, frame.Length - 7 );
                crc.Should ( ).Be ( ( ushort )( frame[frame.Length - 2] | frame[frame.Length - 1] << 8 ) );
                Crc16.ComputeChecksum ( Crc16Algorithm.MassaK, frame, 5, frame.Length - 7 ).Should ( ).Be ( crc );
            }
        }

        [Fact]
        public void MassaKMatchesTheContributedImplementation ( ) {
            // The implementation posted in discussion #19, computed byte by byte.
            var random = new Random ( 19 );
            for ( int length = 0; length < 100; length++ ) {
                var bytes = new byte[length];
                random.NextBytes ( bytes );
                ushort crc = 0;
                for ( int i = 0; i < bytes.Length; i++ ) {
                    crc = ( ushort )( Crc16XmodemTable ( crc >> 8 ) ^ ( crc << 8 ) ^ bytes[i] );
                }
                Crc16MassaK.ComputeChecksum ( bytes ).Should ( ).Be ( crc, $"length {length}" );
            }
        }

        // Entry i of the CRC-16/CCITT (0x1021) table used by the contributed Massa-K implementation.
        static ushort Crc16XmodemTable ( int i ) {
            int r = i << 8;
            for ( int k = 0; k < 8; k++ ) { r = ( r & 0x8000 ) != 0 ? ( r << 1 ) ^ 0x1021 : r << 1; }
            return ( ushort )r;
        }
    }
}
