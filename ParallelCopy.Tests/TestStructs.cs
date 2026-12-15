using System;
using System.Runtime.InteropServices;
using YuuSaku.Buffers;

namespace ParallelCopy.Tests
{
    /// <summary>
    /// 3 バイトの構造体（テスト用）
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Struct3Bytes
    {
        public byte B1;
        public byte B2;
        public byte B3;

        public Struct3Bytes(byte b1, byte b2, byte b3)
        {
            B1 = b1;
            B2 = b2;
            B3 = b3;
        }

        public override bool Equals(object? obj)
        {
            return obj is Struct3Bytes other &&
                   B1 == other.B1 &&
                   B2 == other.B2 &&
                   B3 == other.B3;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(B1, B2, B3);
        }

        public static bool operator ==(Struct3Bytes left, Struct3Bytes right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Struct3Bytes left, Struct3Bytes right)
        {
            return !(left == right);
        }
    }

    /// <summary>
    /// 5 バイトの構造体（テスト用）
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Struct5Bytes
    {
        public byte B1;
        public byte B2;
        public byte B3;
        public byte B4;
        public byte B5;

        public Struct5Bytes(byte b1, byte b2, byte b3, byte b4, byte b5)
        {
            B1 = b1;
            B2 = b2;
            B3 = b3;
            B4 = b4;
            B5 = b5;
        }

        public override bool Equals(object? obj)
        {
            return obj is Struct5Bytes other &&
                   B1 == other.B1 &&
                   B2 == other.B2 &&
                   B3 == other.B3 &&
                   B4 == other.B4 &&
                   B5 == other.B5;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(B1, B2, B3, B4, B5);
        }

        public static bool operator ==(Struct5Bytes left, Struct5Bytes right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Struct5Bytes left, Struct5Bytes right)
        {
            return !(left == right);
        }
    }
}
