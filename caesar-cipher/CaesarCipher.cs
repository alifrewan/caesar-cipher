using System;
using System.Text;

namespace caesar_cipher
{
    /// <summary>Caesar cipher over the English alphabet only; every other character is left unchanged.</summary>
    public static class CaesarCipher
    {
        private const int AlphabetSize = 26;

        public static string Encrypt(string input, int key)
        {
            return Shift(input, NormalizeKey(key));
        }

        public static string Decrypt(string input, int key)
        {
            return Shift(input, AlphabetSize - NormalizeKey(key));
        }

        // Maps any int (negative or above 26) to 0..25.
        private static int NormalizeKey(int key)
        {
            return ((key % AlphabetSize) + AlphabetSize) % AlphabetSize;
        }

        private static string Shift(string input, int shift)
        {
            if (input == null)
                throw new ArgumentNullException("input");

            var output = new StringBuilder(input.Length);
            foreach (char ch in input)
                output.Append(ShiftChar(ch, shift));
            return output.ToString();
        }

        private static char ShiftChar(char ch, int shift)
        {
            char offset;
            if (ch >= 'A' && ch <= 'Z')
                offset = 'A';
            else if (ch >= 'a' && ch <= 'z')
                offset = 'a';
            else
                return ch;

            return (char)((ch - offset + shift) % AlphabetSize + offset);
        }
    }
}

