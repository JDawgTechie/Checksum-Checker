using System;
using System.Security.Cryptography;

namespace ChecksumChecker.Services
{
    public sealed class Crc32 : HashAlgorithm
    {
        private const uint Polynomial = 0xEDB88320;
        private static readonly uint[] Table = CreateTable();
        private uint state;

        public Crc32()
        {
            HashSizeValue = 32;
            Initialize();
        }

        public override void Initialize()
        {
            state = uint.MaxValue;
        }

        protected override void HashCore(byte[] array, int start, int size)
        {
            int end = start + size;
            for (int index = start; index < end; index++)
            {
                state = Table[(state ^ array[index]) & 0xFF] ^ (state >> 8);
            }
        }

        protected override byte[] HashFinal()
        {
            uint value = ~state;
            byte[] result =
            {
                (byte)(value >> 24),
                (byte)(value >> 16),
                (byte)(value >> 8),
                (byte)value
            };
            HashValue = result;
            return result;
        }

        private static uint[] CreateTable()
        {
            uint[] table = new uint[256];
            for (uint index = 0; index < table.Length; index++)
            {
                uint value = index;
                for (int bit = 0; bit < 8; bit++)
                {
                    value = (value & 1) == 0 ? value >> 1 : (value >> 1) ^ Polynomial;
                }
                table[index] = value;
            }
            return table;
        }
    }
}
