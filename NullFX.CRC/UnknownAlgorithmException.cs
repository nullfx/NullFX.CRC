//
// UnknownAlgorithmException.cs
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
using System.Runtime.Serialization;

namespace NullFX.CRC {
    /// <summary>
    /// Thrown by <see cref="Crc16"/> when it is given a <see cref="Crc16Algorithm"/> value it does not define.
    /// </summary>
    [Serializable]
    public class UnknownAlgorithmException : Exception {
        /// <summary>
        /// The algorithm that was requested.
        /// </summary>
        public Crc16Algorithm Algorithm { get; set; }

        /// <summary>
        /// Creates an exception with the default message.
        /// </summary>
        public UnknownAlgorithmException ( ) {
        }

        /// <summary>
        /// Creates an exception for the specified algorithm.
        /// </summary>
        /// <param name="algorithm">The algorithm that was requested</param>
        public UnknownAlgorithmException ( Crc16Algorithm algorithm ) {
            this.Algorithm = algorithm;
        }

        /// <summary>
        /// Creates an exception with the specified message.
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        public UnknownAlgorithmException ( string message ) : base ( message ) {
        }

        /// <summary>
        /// Creates an exception with the specified message and inner exception.
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        /// <param name="innerException">The exception that caused this exception</param>
        public UnknownAlgorithmException ( string message, Exception innerException ) : base ( message, innerException ) {
        }

        /// <summary>
        /// Creates an exception from serialized data.
        /// </summary>
        /// <param name="info">The serialized object data</param>
        /// <param name="context">The source or destination of the serialized data</param>
#if NET8_0_OR_GREATER
        [Obsolete(DiagnosticId = "SYSLIB0051")]
#endif
        protected UnknownAlgorithmException ( SerializationInfo info, StreamingContext context ) : base ( info, context ) {
        }
    }
}