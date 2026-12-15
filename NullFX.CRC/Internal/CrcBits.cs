//
// CrcBits.cs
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
    /// Bit manipulation helpers used when an algorithm's input and output bit orders differ, or when
    /// a caller supplies an initial value for a reflected algorithm.
    /// </summary>
    internal static class CrcBits {
        /// <summary>
        /// Reverses the order of the low <paramref name="width"/> bits of <paramref name="value"/>;
        /// bits above <paramref name="width"/> are discarded.
        /// </summary>
        /// <remarks>
        /// Reverses all 64 bits with six swaps (single bits, pairs, nibbles, bytes, 16 and 32 bit halves),
        /// then shifts the reversed low <paramref name="width"/> bits back down. Constant time, no loop.
        /// It runs at most once per ComputeChecksum call, never per byte.
        /// </remarks>
        internal static ulong Reflect ( ulong value, int width ) {
            value = ( ( value >> 1 ) & 0x5555555555555555UL ) | ( ( value & 0x5555555555555555UL ) << 1 );
            value = ( ( value >> 2 ) & 0x3333333333333333UL ) | ( ( value & 0x3333333333333333UL ) << 2 );
            value = ( ( value >> 4 ) & 0x0F0F0F0F0F0F0F0FUL ) | ( ( value & 0x0F0F0F0F0F0F0F0FUL ) << 4 );
            value = ( ( value >> 8 ) & 0x00FF00FF00FF00FFUL ) | ( ( value & 0x00FF00FF00FF00FFUL ) << 8 );
            value = ( ( value >> 16 ) & 0x0000FFFF0000FFFFUL ) | ( ( value & 0x0000FFFF0000FFFFUL ) << 16 );
            value = ( value >> 32 ) | ( value << 32 );
            return value >> ( 64 - width );
        }
    }
}
