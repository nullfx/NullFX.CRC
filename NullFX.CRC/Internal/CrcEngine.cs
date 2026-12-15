//
// CrcEngine.cs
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

namespace NullFX.CRC {
    /// <summary>
    /// The table-driven CRC loops shared by every algorithm in the library.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every algorithm is run in one of two register layouts, using the smallest of
    /// 8, 16, 32 or 64 bits that holds its width (the "container"):
    /// </para>
    /// <list type="bullet">
    /// <item><description><b>Reflected</b> (refin=true): the register holds the reflected CRC in its
    /// low bits and is shifted right. This works unchanged for any width.</description></item>
    /// <item><description><b>Normal</b> (refin=false): the register is left-aligned in the container
    /// and shifted left. An algorithm narrower than its container uses a polynomial and initial value
    /// shifted left by (container - width) bits, and its result is shifted back down when it is
    /// finished.</description></item>
    /// </list>
    /// <para>
    /// Both layouts use "slicing-by-8": eight bytes are folded into the register per step using eight
    /// 256-entry tables (table k holds the effect of a byte followed by k zero bytes). The tail, and
    /// any input shorter than eight bytes, is processed one byte at a time with the first table,
    /// which is the classic single-table CRC algorithm. Each algorithm class declares all eight tables
    /// as one pre-computed 2048-entry literal array, so nothing is computed when a class is loaded.
    /// </para>
    /// <para>
    /// Callers validate the range before calling, so these methods do not.
    /// </para>
    /// </remarks>
    internal static class CrcEngine {
        // ---------------------------------------------------------------------------------
        // Reflected (LSB-first) register layout
        // ---------------------------------------------------------------------------------

        internal static byte Reflected8 ( byte[] table, byte crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint lo = c ^ ( uint )( data[i] | data[i + 1] << 8 | data[i + 2] << 16 | data[i + 3] << 24 );
                uint hi = ( uint )( data[i + 4] | data[i + 5] << 8 | data[i + 6] << 16 | data[i + 7] << 24 );
                c = ( uint )( table[0x700 + ( lo & 0xFF )] ^ table[0x600 + ( ( lo >> 8 ) & 0xFF )] ^ table[0x500 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x400 + ( lo >> 24 )]
                            ^ table[0x300 + ( hi & 0xFF )] ^ table[0x200 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x100 + ( ( hi >> 16 ) & 0xFF )] ^ table[hi >> 24] );
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = table[( c ^ data[i] ) & 0xFF];
            }
            return ( byte )c;
        }

        internal static ushort Reflected16 ( ushort[] table, ushort crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint lo = c ^ ( uint )( data[i] | data[i + 1] << 8 | data[i + 2] << 16 | data[i + 3] << 24 );
                uint hi = ( uint )( data[i + 4] | data[i + 5] << 8 | data[i + 6] << 16 | data[i + 7] << 24 );
                c = ( uint )( table[0x700 + ( lo & 0xFF )] ^ table[0x600 + ( ( lo >> 8 ) & 0xFF )] ^ table[0x500 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x400 + ( lo >> 24 )]
                            ^ table[0x300 + ( hi & 0xFF )] ^ table[0x200 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x100 + ( ( hi >> 16 ) & 0xFF )] ^ table[hi >> 24] );
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( c >> 8 ) ^ table[( c ^ data[i] ) & 0xFF];
            }
            return ( ushort )c;
        }

        internal static uint Reflected32 ( uint[] table, uint crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint lo = c ^ ( uint )( data[i] | data[i + 1] << 8 | data[i + 2] << 16 | data[i + 3] << 24 );
                uint hi = ( uint )( data[i + 4] | data[i + 5] << 8 | data[i + 6] << 16 | data[i + 7] << 24 );
                c = table[0x700 + ( lo & 0xFF )] ^ table[0x600 + ( ( lo >> 8 ) & 0xFF )] ^ table[0x500 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x400 + ( lo >> 24 )]
                  ^ table[0x300 + ( hi & 0xFF )] ^ table[0x200 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x100 + ( ( hi >> 16 ) & 0xFF )] ^ table[hi >> 24];
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( c >> 8 ) ^ table[( c ^ data[i] ) & 0xFF];
            }
            return c;
        }

        internal static ulong Reflected64 ( ulong[] table, ulong crc, byte[] data, int start, int length ) {
            ulong c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint lo = ( uint )c ^ ( uint )( data[i] | data[i + 1] << 8 | data[i + 2] << 16 | data[i + 3] << 24 );
                uint hi = ( uint )( c >> 32 ) ^ ( uint )( data[i + 4] | data[i + 5] << 8 | data[i + 6] << 16 | data[i + 7] << 24 );
                c = table[0x700 + ( lo & 0xFF )] ^ table[0x600 + ( ( lo >> 8 ) & 0xFF )] ^ table[0x500 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x400 + ( lo >> 24 )]
                  ^ table[0x300 + ( hi & 0xFF )] ^ table[0x200 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x100 + ( ( hi >> 16 ) & 0xFF )] ^ table[hi >> 24];
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( c >> 8 ) ^ table[( c ^ data[i] ) & 0xFF];
            }
            return c;
        }

        // ---------------------------------------------------------------------------------
        // Normal (MSB-first) register layout, left-aligned in the container
        // ---------------------------------------------------------------------------------

        internal static byte Normal8 ( byte[] table, byte crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint hi = ( c << 24 ) ^ ( uint )( data[i] << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3] );
                uint lo = ( uint )( data[i + 4] << 24 | data[i + 5] << 16 | data[i + 6] << 8 | data[i + 7] );
                c = ( uint )( table[0x700 + ( hi >> 24 )] ^ table[0x600 + ( ( hi >> 16 ) & 0xFF )] ^ table[0x500 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x400 + ( hi & 0xFF )]
                            ^ table[0x300 + ( lo >> 24 )] ^ table[0x200 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x100 + ( ( lo >> 8 ) & 0xFF )] ^ table[lo & 0xFF] );
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = table[c ^ data[i]];
            }
            return ( byte )c;
        }

        internal static ushort Normal16 ( ushort[] table, ushort crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint hi = ( c << 16 ) ^ ( uint )( data[i] << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3] );
                uint lo = ( uint )( data[i + 4] << 24 | data[i + 5] << 16 | data[i + 6] << 8 | data[i + 7] );
                c = ( uint )( table[0x700 + ( hi >> 24 )] ^ table[0x600 + ( ( hi >> 16 ) & 0xFF )] ^ table[0x500 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x400 + ( hi & 0xFF )]
                            ^ table[0x300 + ( lo >> 24 )] ^ table[0x200 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x100 + ( ( lo >> 8 ) & 0xFF )] ^ table[lo & 0xFF] );
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( ( c << 8 ) & 0xFFFF ) ^ table[( c >> 8 ) ^ data[i]];
            }
            return ( ushort )c;
        }

        internal static uint Normal32 ( uint[] table, uint crc, byte[] data, int start, int length ) {
            uint c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint hi = c ^ ( uint )( data[i] << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3] );
                uint lo = ( uint )( data[i + 4] << 24 | data[i + 5] << 16 | data[i + 6] << 8 | data[i + 7] );
                c = table[0x700 + ( hi >> 24 )] ^ table[0x600 + ( ( hi >> 16 ) & 0xFF )] ^ table[0x500 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x400 + ( hi & 0xFF )]
                  ^ table[0x300 + ( lo >> 24 )] ^ table[0x200 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x100 + ( ( lo >> 8 ) & 0xFF )] ^ table[lo & 0xFF];
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( c << 8 ) ^ table[( c >> 24 ) ^ data[i]];
            }
            return c;
        }

        internal static ulong Normal64 ( ulong[] table, ulong crc, byte[] data, int start, int length ) {
            ulong c = crc;
            int i = start;
            int end = start + length;
            while ( end - i >= 8 ) {
                uint hi = ( uint )( c >> 32 ) ^ ( uint )( data[i] << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3] );
                uint lo = ( uint )c ^ ( uint )( data[i + 4] << 24 | data[i + 5] << 16 | data[i + 6] << 8 | data[i + 7] );
                c = table[0x700 + ( hi >> 24 )] ^ table[0x600 + ( ( hi >> 16 ) & 0xFF )] ^ table[0x500 + ( ( hi >> 8 ) & 0xFF )] ^ table[0x400 + ( hi & 0xFF )]
                  ^ table[0x300 + ( lo >> 24 )] ^ table[0x200 + ( ( lo >> 16 ) & 0xFF )] ^ table[0x100 + ( ( lo >> 8 ) & 0xFF )] ^ table[lo & 0xFF];
                i += 8;
            }
            for ( ; i < end; ++i ) {
                c = ( c << 8 ) ^ table[( c >> 56 ) ^ data[i]];
            }
            return c;
        }
    }
}
