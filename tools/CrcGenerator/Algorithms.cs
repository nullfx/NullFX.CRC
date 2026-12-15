//
// Algorithms.cs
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

namespace NullFX.CRC.Generator;

/// <summary>How an algorithm feeds message bytes into its register.</summary>
enum AlgorithmKind {
    /// <summary>The standard (direct) CRC model described by the RevEng catalogue.</summary>
    Standard,
    /// <summary>The Massa-K scale protocol CRC: bytes enter the low end of the register after the shift.</summary>
    MassaK,
}

/// <summary>
/// One CRC algorithm in the Rocksoft/RevEng parameter model. Poly, Init and XorOut are given the way the
/// catalogue gives them: Poly in normal (MSB-first) form without the x^Width term, Init unreflected.
/// </summary>
sealed record CrcDefinition (
    string Name, string Member, int Width, ulong Poly, ulong Init, bool RefIn, bool RefOut, ulong XorOut, ulong Check, string Aliases ) {

    public AlgorithmKind Kind { get; init; } = AlgorithmKind.Standard;

    /// <summary>True when the parameters and check value come from the RevEng catalogue.</summary>
    public bool Catalogued { get; init; } = true;

    /// <summary>Extra sentences for the class documentation.</summary>
    public string? Notes { get; init; }

    public string ClassName => $"Crc{Width}{Member}";
    public string EnumName => $"Crc{Width}Algorithm";
    public string FacadeName => $"Crc{Width}";
    public int Container => Width <= 8 ? 8 : Width <= 16 ? 16 : Width <= 32 ? 32 : 64;
    public int Shift => RefIn ? 0 : Container - Width;
    public ulong Mask => Width == 64 ? ulong.MaxValue : ( 1UL << Width ) - 1;
    public ulong ContainerMask => Container == 64 ? ulong.MaxValue : ( 1UL << Container ) - 1;
    public string TypeName => Container switch { 8 => "byte", 16 => "ushort", 32 => "uint", _ => "ulong" };
    public int HexDigits => ( Width + 3 ) / 4;
}

static class Algorithms {
    /// <summary>
    /// Every polynomial in Wikipedia's "Polynomial representations" table, in each parameterisation that the
    /// RevEng CRC catalogue (https://reveng.sourceforge.io/crc-catalogue/all.htm) registers for it, plus CRC-1
    /// and the Massa-K CRC. Columns: name, member, width, poly, init, refin, refout, xorout, check, aliases.
    /// </summary>
    public static readonly CrcDefinition[] All = {
            new ( "CRC-1", "Parity", 1, 0x1, 0x0, false, false, 0x0, 0x1, "parity bit" ) {
                Catalogued = false,
                Notes = "The CRC-1 polynomial x + 1 with no initial value or final XOR, which is the even parity bit of the input. It is listed by Wikipedia but has no RevEng catalogue entry.",
            },
            new ( "CRC-3/GSM", "Gsm", 3, 0x3, 0x0, false, false, 0x7, 0x4, "" ),
            new ( "CRC-3/ROHC", "Rohc", 3, 0x3, 0x7, true, true, 0x0, 0x6, "" ),
            new ( "CRC-4/G-704", "G704", 4, 0x3, 0x0, true, true, 0x0, 0x7, "CRC-4/ITU" ),
            new ( "CRC-4/INTERLAKEN", "Interlaken", 4, 0x3, 0xF, false, false, 0xF, 0xB, "" ),
            new ( "CRC-5/EPC-C1G2", "EpcC1G2", 5, 0x09, 0x09, false, false, 0x00, 0x00, "CRC-5/EPC" ),
            new ( "CRC-5/G-704", "G704", 5, 0x15, 0x00, true, true, 0x00, 0x07, "CRC-5/ITU" ),
            new ( "CRC-5/USB", "Usb", 5, 0x05, 0x1F, true, true, 0x1F, 0x19, "" ),
            new ( "CRC-6/CDMA2000-A", "Cdma2000A", 6, 0x27, 0x3F, false, false, 0x00, 0x0D, "" ),
            new ( "CRC-6/CDMA2000-B", "Cdma2000B", 6, 0x07, 0x3F, false, false, 0x00, 0x3B, "" ),
            new ( "CRC-6/DARC", "Darc", 6, 0x19, 0x00, true, true, 0x00, 0x26, "" ),
            new ( "CRC-6/G-704", "G704", 6, 0x03, 0x00, true, true, 0x00, 0x06, "CRC-6/ITU" ),
            new ( "CRC-6/GSM", "Gsm", 6, 0x2F, 0x00, false, false, 0x3F, 0x13, "" ),
            new ( "CRC-7/MMC", "Mmc", 7, 0x09, 0x00, false, false, 0x00, 0x75, "CRC-7" ),
            new ( "CRC-8/AUTOSAR", "Autosar", 8, 0x2F, 0xFF, false, false, 0xFF, 0xDF, "" ),
            new ( "CRC-8/BLUETOOTH", "Bluetooth", 8, 0xA7, 0x00, true, true, 0x00, 0x26, "" ),
            new ( "CRC-8/CDMA2000", "Cdma2000", 8, 0x9B, 0xFF, false, false, 0x00, 0xDA, "" ),
            new ( "CRC-8/DARC", "Darc", 8, 0x39, 0x00, true, true, 0x00, 0x15, "" ),
            new ( "CRC-8/DVB-S2", "DvbS2", 8, 0xD5, 0x00, false, false, 0x00, 0xBC, "" ),
            new ( "CRC-8/GSM-A", "GsmA", 8, 0x1D, 0x00, false, false, 0x00, 0x37, "" ),
            new ( "CRC-8/GSM-B", "GsmB", 8, 0x49, 0x00, false, false, 0xFF, 0x94, "" ),
            new ( "CRC-8/HITAG", "Hitag", 8, 0x1D, 0xFF, false, false, 0x00, 0xB4, "" ),
            new ( "CRC-8/I-432-1", "I4321", 8, 0x07, 0x00, false, false, 0x55, 0xA1, "CRC-8/ITU" ),
            new ( "CRC-8/I-CODE", "ICode", 8, 0x1D, 0xFD, false, false, 0x00, 0x7E, "" ),
            new ( "CRC-8/LTE", "Lte", 8, 0x9B, 0x00, false, false, 0x00, 0xEA, "" ),
            new ( "CRC-8/MAXIM-DOW", "MaximDow", 8, 0x31, 0x00, true, true, 0x00, 0xA1, "CRC-8/MAXIM, DOW-CRC" ),
            new ( "CRC-8/MIFARE-MAD", "MifareMad", 8, 0x1D, 0xC7, false, false, 0x00, 0x99, "" ),
            new ( "CRC-8/NRSC-5", "Nrsc5", 8, 0x31, 0xFF, false, false, 0x00, 0xF7, "" ),
            new ( "CRC-8/OPENSAFETY", "OpenSafety", 8, 0x2F, 0x00, false, false, 0x00, 0x3E, "" ),
            new ( "CRC-8/ROHC", "Rohc", 8, 0x07, 0xFF, true, true, 0x00, 0xD0, "" ),
            new ( "CRC-8/SAE-J1850", "SaeJ1850", 8, 0x1D, 0xFF, false, false, 0xFF, 0x4B, "" ),
            new ( "CRC-8/SMBUS", "Smbus", 8, 0x07, 0x00, false, false, 0x00, 0xF4, "CRC-8" ),
            new ( "CRC-8/TECH-3250", "Tech3250", 8, 0x1D, 0xFF, true, true, 0x00, 0x97, "CRC-8/AES, CRC-8/EBU" ),
            new ( "CRC-8/WCDMA", "Wcdma", 8, 0x9B, 0x00, true, true, 0x00, 0x25, "" ),
            new ( "CRC-10/ATM", "Atm", 10, 0x233, 0x000, false, false, 0x000, 0x199, "CRC-10, CRC-10/I-610" ),
            new ( "CRC-10/CDMA2000", "Cdma2000", 10, 0x3D9, 0x3FF, false, false, 0x000, 0x233, "" ),
            new ( "CRC-10/GSM", "Gsm", 10, 0x175, 0x000, false, false, 0x3FF, 0x12A, "" ),
            new ( "CRC-11/FLEXRAY", "FlexRay", 11, 0x385, 0x01A, false, false, 0x000, 0x5A3, "CRC-11" ),
            new ( "CRC-12/CDMA2000", "Cdma2000", 12, 0xF13, 0xFFF, false, false, 0x000, 0xD4D, "" ),
            new ( "CRC-12/DECT", "Dect", 12, 0x80F, 0x000, false, false, 0x000, 0xF5B, "X-CRC-12" ),
            new ( "CRC-12/GSM", "Gsm", 12, 0xD31, 0x000, false, false, 0xFFF, 0xB34, "" ),
            new ( "CRC-12/UMTS", "Umts", 12, 0x80F, 0x000, false, true, 0x000, 0xDAF, "CRC-12/3GPP" ),
            new ( "CRC-13/BBC", "Bbc", 13, 0x1CF5, 0x0000, false, false, 0x0000, 0x04FA, "" ),
            new ( "CRC-14/DARC", "Darc", 14, 0x0805, 0x0000, true, true, 0x0000, 0x082D, "" ),
            new ( "CRC-14/GSM", "Gsm", 14, 0x202D, 0x0000, false, false, 0x3FFF, 0x30AE, "" ),
            new ( "CRC-15/CAN", "Can", 15, 0x4599, 0x0000, false, false, 0x0000, 0x059E, "CRC-15" ),
            new ( "CRC-15/MPT1327", "Mpt1327", 15, 0x6815, 0x0000, false, false, 0x0001, 0x2566, "" ),
            new ( "CRC-16/ARC", "Arc", 16, 0x8005, 0x0000, true, true, 0x0000, 0xBB3D, "ARC, CRC-16, CRC-16/LHA, CRC-IBM" ),
            new ( "CRC-16/CDMA2000", "Cdma2000", 16, 0xC867, 0xFFFF, false, false, 0x0000, 0x4C06, "" ),
            new ( "CRC-16/CMS", "Cms", 16, 0x8005, 0xFFFF, false, false, 0x0000, 0xAEE7, "" ),
            new ( "CRC-16/DDS-110", "Dds110", 16, 0x8005, 0x800D, false, false, 0x0000, 0x9ECF, "" ),
            new ( "CRC-16/DECT-R", "DectR", 16, 0x0589, 0x0000, false, false, 0x0001, 0x007E, "R-CRC-16" ),
            new ( "CRC-16/DECT-X", "DectX", 16, 0x0589, 0x0000, false, false, 0x0000, 0x007F, "X-CRC-16" ),
            new ( "CRC-16/DNP", "Dnp", 16, 0x3D65, 0x0000, true, true, 0xFFFF, 0xEA82, "" ),
            new ( "CRC-16/EN-13757", "En13757", 16, 0x3D65, 0x0000, false, false, 0xFFFF, 0xC2B7, "" ),
            new ( "CRC-16/GENIBUS", "Genibus", 16, 0x1021, 0xFFFF, false, false, 0xFFFF, 0xD64E, "CRC-16/DARC, CRC-16/EPC, CRC-16/EPC-C1G2, CRC-16/I-CODE" ),
            new ( "CRC-16/GSM", "Gsm", 16, 0x1021, 0x0000, false, false, 0xFFFF, 0xCE3C, "" ),
            new ( "CRC-16/IBM-3740", "Ibm3740", 16, 0x1021, 0xFFFF, false, false, 0x0000, 0x29B1, "CRC-16/AUTOSAR, CRC-16/CCITT-FALSE" ),
            new ( "CRC-16/IBM-SDLC", "IbmSdlc", 16, 0x1021, 0xFFFF, true, true, 0xFFFF, 0x906E, "CRC-16/ISO-HDLC, CRC-16/ISO-IEC-14443-3-B, CRC-16/X-25, CRC-B, X-25" ),
            new ( "CRC-16/ISO-IEC-14443-3-A", "IsoIec144433A", 16, 0x1021, 0xC6C6, true, true, 0x0000, 0xBF05, "CRC-A" ),
            new ( "CRC-16/KERMIT", "Kermit", 16, 0x1021, 0x0000, true, true, 0x0000, 0x2189, "CRC-16/BLUETOOTH, CRC-16/CCITT, CRC-16/CCITT-TRUE, CRC-16/V-41-LSB, CRC-CCITT, KERMIT" ),
            new ( "CRC-16/M17", "M17", 16, 0x5935, 0xFFFF, false, false, 0x0000, 0x772B, "" ),
            new ( "CRC-16/MAXIM-DOW", "MaximDow", 16, 0x8005, 0x0000, true, true, 0xFFFF, 0x44C2, "CRC-16/MAXIM" ),
            new ( "CRC-16/MCRF4XX", "Mcrf4xx", 16, 0x1021, 0xFFFF, true, true, 0x0000, 0x6F91, "" ),
            new ( "CRC-16/MODBUS", "Modbus", 16, 0x8005, 0xFFFF, true, true, 0x0000, 0x4B37, "MODBUS" ),
            new ( "CRC-16/OPENSAFETY-A", "OpenSafetyA", 16, 0x5935, 0x0000, false, false, 0x0000, 0x5D38, "" ),
            new ( "CRC-16/OPENSAFETY-B", "OpenSafetyB", 16, 0x755B, 0x0000, false, false, 0x0000, 0x20FE, "" ),
            new ( "CRC-16/PROFIBUS", "Profibus", 16, 0x1DCF, 0xFFFF, false, false, 0xFFFF, 0xA819, "CRC-16/IEC-61158-2" ),
            new ( "CRC-16/RIELLO", "Riello", 16, 0x1021, 0xB2AA, true, true, 0x0000, 0x63D0, "" ),
            new ( "CRC-16/SPI-FUJITSU", "SpiFujitsu", 16, 0x1021, 0x1D0F, false, false, 0x0000, 0xE5CC, "CRC-16/AUG-CCITT" ),
            new ( "CRC-16/T10-DIF", "T10Dif", 16, 0x8BB7, 0x0000, false, false, 0x0000, 0xD0DB, "" ),
            new ( "CRC-16/TMS37157", "Tms37157", 16, 0x1021, 0x89EC, true, true, 0x0000, 0x26B1, "" ),
            new ( "CRC-16/UMTS", "Umts", 16, 0x8005, 0x0000, false, false, 0x0000, 0xFEE8, "CRC-16/BUYPASS, CRC-16/VERIFONE" ),
            new ( "CRC-16/USB", "Usb", 16, 0x8005, 0xFFFF, true, true, 0xFFFF, 0xB4C8, "" ),
            new ( "CRC-16/XMODEM", "Xmodem", 16, 0x1021, 0x0000, false, false, 0x0000, 0x31C3, "CRC-16/ACORN, CRC-16/LTE, CRC-16/V-41-MSB, XMODEM, ZMODEM" ),
            new ( "CRC-17/CAN-FD", "CanFd", 17, 0x1685B, 0x00000, false, false, 0x00000, 0x04F03, "" ),
            new ( "CRC-21/CAN-FD", "CanFd", 21, 0x102899, 0x000000, false, false, 0x000000, 0x0ED841, "" ),
            new ( "CRC-24/FLEXRAY-A", "FlexRayA", 24, 0x5D6DCB, 0xFEDCBA, false, false, 0x000000, 0x7979BD, "" ),
            new ( "CRC-24/FLEXRAY-B", "FlexRayB", 24, 0x5D6DCB, 0xABCDEF, false, false, 0x000000, 0x1F23B8, "" ),
            new ( "CRC-24/LTE-A", "LteA", 24, 0x864CFB, 0x000000, false, false, 0x000000, 0xCDE703, "" ),
            new ( "CRC-24/LTE-B", "LteB", 24, 0x800063, 0x000000, false, false, 0x000000, 0x23EF52, "" ),
            new ( "CRC-24/OPENPGP", "OpenPgp", 24, 0x864CFB, 0xB704CE, false, false, 0x000000, 0x21CF02, "CRC-24" ),
            new ( "CRC-24/OS-9", "Os9", 24, 0x800063, 0xFFFFFF, false, false, 0xFFFFFF, 0x200FA5, "" ),
            new ( "CRC-30/CDMA", "Cdma", 30, 0x2030B9C7, 0x3FFFFFFF, false, false, 0x3FFFFFFF, 0x04C34ABF, "" ),
            new ( "CRC-32/AIXM", "Aixm", 32, 0x814141AB, 0x00000000, false, false, 0x00000000, 0x3010BF7F, "CRC-32Q" ),
            new ( "CRC-32/BZIP2", "Bzip2", 32, 0x04C11DB7, 0xFFFFFFFF, false, false, 0xFFFFFFFF, 0xFC891918, "CRC-32/AAL5, CRC-32/DECT-B, B-CRC-32" ),
            new ( "CRC-32/CKSUM", "Cksum", 32, 0x04C11DB7, 0x00000000, false, false, 0xFFFFFFFF, 0x765E7680, "CKSUM, CRC-32/POSIX" ),
            new ( "CRC-32/ISCSI", "Iscsi", 32, 0x1EDC6F41, 0xFFFFFFFF, true, true, 0xFFFFFFFF, 0xE3069283, "CRC-32/BASE91-C, CRC-32/CASTAGNOLI, CRC-32/INTERLAKEN, CRC-32C, CRC-32/NVME" ),
            new ( "CRC-32/ISO-HDLC", "IsoHdlc", 32, 0x04C11DB7, 0xFFFFFFFF, true, true, 0xFFFFFFFF, 0xCBF43926, "CRC-32, CRC-32/ADCCP, CRC-32/V-42, CRC-32/XZ, PKZIP" ),
            new ( "CRC-32/JAMCRC", "JamCrc", 32, 0x04C11DB7, 0xFFFFFFFF, true, true, 0x00000000, 0x340BC6D9, "JAMCRC" ),
            new ( "CRC-32/MEF", "Mef", 32, 0x741B8CD7, 0xFFFFFFFF, true, true, 0x00000000, 0xD2C22F51, "" ),
            new ( "CRC-32/MPEG-2", "Mpeg2", 32, 0x04C11DB7, 0xFFFFFFFF, false, false, 0x00000000, 0x0376E6E7, "" ),
            new ( "CRC-40/GSM", "Gsm", 40, 0x0004820009, 0x0000000000, false, false, 0xFFFFFFFFFF, 0xD4164FC646, "" ),
            new ( "CRC-64/ECMA-182", "Ecma182", 64, 0x42F0E1EBA9EA3693, 0x0000000000000000, false, false, 0x0000000000000000, 0x6C40DF5F0B497347, "CRC-64" ),
            new ( "CRC-64/GO-ISO", "GoIso", 64, 0x000000000000001B, 0xFFFFFFFFFFFFFFFF, true, true, 0xFFFFFFFFFFFFFFFF, 0xB90956C775A41001, "" ),
            new ( "CRC-64/NVME", "Nvme", 64, 0xAD93D23594C93659, 0xFFFFFFFFFFFFFFFF, true, true, 0xFFFFFFFFFFFFFFFF, 0xAE8B14860A799888, "" ),
            new ( "CRC-64/WE", "We", 64, 0x42F0E1EBA9EA3693, 0xFFFFFFFFFFFFFFFF, false, false, 0xFFFFFFFFFFFFFFFF, 0x62EC59E3F1A4F00A, "" ),
            new ( "CRC-64/XZ", "Xz", 64, 0x42F0E1EBA9EA3693, 0xFFFFFFFFFFFFFFFF, true, true, 0xFFFFFFFFFFFFFFFF, 0x995DC9BBDF1939FA, "CRC-64/GO-ECMA" ),
            new ( "CRC-16/MASSA-K", "MassaK", 16, 0x1021, 0x0000, false, false, 0x0000, 0x0000, "" ) {
                Kind = AlgorithmKind.MassaK,
                Catalogued = false,
                Notes = "Used by Massa-K scales (protocol 100). It uses the CCITT polynomial, but each byte is XORed into the low end of the register after the register is shifted, so its results differ from CRC-16/XMODEM. It has no RevEng catalogue entry; its check value comes from the reference algorithm in the Massa-K protocol documentation. Requested in https://github.com/nullfx/NullFX.CRC/discussions/19.",
            },
    };
}
