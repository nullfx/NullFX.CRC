//
// ReferenceCrc.cs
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


namespace NullFX.CRC.Tests {
    /// <summary>
    /// Deliberately simple, table-free CRC implementations used as the source of truth in the tests.
    /// </summary>
    public static class ReferenceCrc {
        /// <summary>
        /// Computes a CRC one bit at a time, exactly as the Rocksoft / RevEng parameter model defines it.
        /// </summary>
        public static ulong Compute ( CrcAlgorithmInfo a, byte[] data, int start, int length ) => Compute ( a, data, start, length, a.InitialValue );

        /// <inheritdoc cref="Compute(CrcAlgorithmInfo, byte[], int, int)"/>
        public static ulong Compute ( CrcAlgorithmInfo a, byte[] data, int start, int length, ulong initialValue ) {
            if ( a.IsMassaK ) { return MassaK ( data, start, length, ( ushort )initialValue ); }
            ulong top = 1UL << ( a.Width - 1 );
            ulong crc = initialValue & a.Mask;
            for ( int i = start; i < start + length; i++ ) {
                int b = a.ReflectIn ? ( int )Reflect ( data[i], 8 ) : data[i];
                for ( int bit = 7; bit >= 0; bit-- ) {
                    bool feedback = ( ( crc & top ) != 0 ) ^ ( ( ( b >> bit ) & 1 ) != 0 );
                    crc = ( crc << 1 ) & a.Mask;
                    if ( feedback ) { crc ^= a.Polynomial; }
                }
            }
            if ( a.ReflectOut ) { crc = Reflect ( crc, a.Width ); }
            return ( crc ^ a.XorOut ) & a.Mask;
        }

        /// <summary>
        /// The CRC16 routine published in the Massa-K scale protocol documentation.
        /// </summary>
        public static ulong MassaK ( byte[] data, int start, int length, ushort crc ) {
            for ( int k = start; k < start + length; k++ ) {
                ushort a = 0;
                ushort temp = ( ushort )( ( crc >> 8 ) << 8 );
                for ( int bits = 0; bits < 8; bits++ ) {
                    a = ( ( temp ^ a ) & 0x8000 ) != 0 ? ( ushort )( ( a << 1 ) ^ 0x1021 ) : ( ushort )( a << 1 );
                    temp = ( ushort )( temp << 1 );
                }
                crc = ( ushort )( a ^ ( crc << 8 ) ^ ( data[k] & 0xFF ) );
            }
            return crc;
        }

        public static ulong Reflect ( ulong value, int width ) {
            ulong result = 0;
            for ( int i = 0; i < width; i++ ) {
                result = ( result << 1 ) | ( value & 1 );
                value >>= 1;
            }
            return result;
        }
    }
}
