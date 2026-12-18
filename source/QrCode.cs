using System;
using System.Collections.Generic;
using System.Text;

// A QR code for the web page's address: byte mode, error correction level M, versions 1 to 6
// (up to 106 bytes), which is plenty for http://address:port/?k=key. Follows ISO/IEC 18004.
public static class QrCode
{
    // Per version 1..6 at level M: error correction codewords per block, and number of blocks.
    private static readonly int[] EccPerBlock = { 0, 10, 16, 26, 18, 24, 16 };
    private static readonly int[] Blocks = { 0, 1, 1, 1, 2, 2, 4 };
    private static readonly int[] TotalCodewords = { 0, 26, 44, 70, 100, 134, 172 };

    // true = dark module; null if the text is too long.
    public static bool[,] Encode(string text)
    {
        byte[] data = Encoding.UTF8.GetBytes(text);
        for (int version = 1; version <= 6; version++)
        {
            int dataCodewords = TotalCodewords[version] - EccPerBlock[version] * Blocks[version];
            if (4 + 8 + data.Length * 8 <= dataCodewords * 8) return Build(version, data, dataCodewords);
        }
        return null;
    }

    private static bool[,] Build(int version, byte[] data, int dataCodewords)
    {
        // Mode 0100 (byte), 8-bit length, the bytes, terminator, then pad bytes.
        List<bool> bits = new List<bool>();
        AppendBits(bits, 4, 4);
        AppendBits(bits, data.Length, 8);
        foreach (byte b in data) AppendBits(bits, b, 8);
        AppendBits(bits, 0, Math.Min(4, dataCodewords * 8 - bits.Count));
        while (bits.Count % 8 != 0) bits.Add(false);
        byte[] codewords = new byte[dataCodewords];
        for (int i = 0; i < bits.Count; i++) if (bits[i]) codewords[i >> 3] |= (byte)(0x80 >> (i & 7));
        for (int i = bits.Count / 8, pad = 0; i < dataCodewords; i++, pad++) codewords[i] = (byte)(pad % 2 == 0 ? 0xEC : 0x11);

        byte[] all = Interleave(version, codewords);
        int size = version * 4 + 17;
        bool[,] modules = new bool[size, size];
        bool[,] function = new bool[size, size];
        DrawFunctionPatterns(version, modules, function);
        PlaceData(all, modules, function);

        int bestMask = 0;
        int bestPenalty = int.MaxValue;
        for (int mask = 0; mask < 8; mask++)
        {
            ApplyMask(mask, modules, function);
            DrawFormat(mask, modules, function);
            int penalty = Penalty(modules);
            if (penalty < bestPenalty)
            {
                bestPenalty = penalty;
                bestMask = mask;
            }
            ApplyMask(mask, modules, function); // XOR again undoes it
        }
        ApplyMask(bestMask, modules, function);
        DrawFormat(bestMask, modules, function);
        return modules;
    }

    private static void AppendBits(List<bool> bits, int value, int count)
    {
        for (int i = count - 1; i >= 0; i--) bits.Add(((value >> i) & 1) != 0);
    }

    // Splits the data into equal blocks, adds Reed-Solomon codewords, then takes them column by column.
    private static byte[] Interleave(int version, byte[] data)
    {
        int blocks = Blocks[version];
        int ecc = EccPerBlock[version];
        int perBlock = data.Length / blocks;
        byte[] generator = Generator(ecc);
        List<byte> result = new List<byte>();
        byte[][] dataBlocks = new byte[blocks][];
        byte[][] eccBlocks = new byte[blocks][];
        for (int b = 0; b < blocks; b++)
        {
            dataBlocks[b] = new byte[perBlock];
            Array.Copy(data, b * perBlock, dataBlocks[b], 0, perBlock);
            eccBlocks[b] = Remainder(dataBlocks[b], generator);
        }
        for (int i = 0; i < perBlock; i++) for (int b = 0; b < blocks; b++) result.Add(dataBlocks[b][i]);
        for (int i = 0; i < ecc; i++) for (int b = 0; b < blocks; b++) result.Add(eccBlocks[b][i]);
        return result.ToArray();
    }

    // GF(256) with the QR polynomial x^8 + x^4 + x^3 + x^2 + 1.
    private static byte Multiply(byte x, byte y)
    {
        int z = 0;
        for (int i = 7; i >= 0; i--)
        {
            z = (z << 1) ^ ((z >> 7) * 0x11D);
            z ^= ((y >> i) & 1) * x;
        }
        return (byte)z;
    }

    // Coefficients of (x - 2^0)(x - 2^1)...(x - 2^(degree-1)), highest power first, leading 1 left out.
    private static byte[] Generator(int degree)
    {
        byte[] result = new byte[degree];
        result[degree - 1] = 1;
        byte root = 1;
        for (int i = 0; i < degree; i++)
        {
            for (int j = 0; j < degree; j++)
            {
                result[j] = Multiply(result[j], root);
                if (j + 1 < degree) result[j] ^= result[j + 1];
            }
            root = Multiply(root, 2);
        }
        return result;
    }

    private static byte[] Remainder(byte[] data, byte[] generator)
    {
        byte[] result = new byte[generator.Length];
        foreach (byte b in data)
        {
            byte factor = (byte)(b ^ result[0]);
            Array.Copy(result, 1, result, 0, result.Length - 1);
            result[result.Length - 1] = 0;
            for (int i = 0; i < result.Length; i++) result[i] ^= Multiply(generator[i], factor);
        }
        return result;
    }

    private static void Set(bool[,] modules, bool[,] function, int x, int y, bool dark)
    {
        modules[y, x] = dark;
        function[y, x] = true;
    }

    private static void DrawFunctionPatterns(int version, bool[,] modules, bool[,] function)
    {
        int size = modules.GetLength(0);
        for (int i = 0; i < size; i++)
        {
            Set(modules, function, 6, i, i % 2 == 0);
            Set(modules, function, i, 6, i % 2 == 0);
        }
        DrawFinder(3, 3, modules, function);
        DrawFinder(size - 4, 3, modules, function);
        DrawFinder(3, size - 4, modules, function);
        if (version >= 2)
        {
            // Versions 2 to 6 have one alignment pattern, near the bottom right corner.
            int at = version * 4 + 10;
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                    Set(modules, function, at + dx, at + dy, Math.Max(Math.Abs(dx), Math.Abs(dy)) != 1);
        }
        DrawFormat(0, modules, function); // reserves the format areas; drawn again once the mask is chosen
    }

    private static void DrawFinder(int cx, int cy, bool[,] modules, bool[,] function)
    {
        int size = modules.GetLength(0);
        for (int dy = -4; dy <= 4; dy++)
            for (int dx = -4; dx <= 4; dx++)
            {
                int x = cx + dx, y = cy + dy;
                if (x < 0 || y < 0 || x >= size || y >= size) continue;
                int distance = Math.Max(Math.Abs(dx), Math.Abs(dy));
                Set(modules, function, x, y, distance != 2 && distance != 4);
            }
    }

    // 15 format bits: level M (00) and the mask, BCH-protected, XORed with 101010000010010.
    public static int FormatBits(int mask)
    {
        int data = mask; // level M is 00
        int remainder = data;
        for (int i = 0; i < 10; i++) remainder = (remainder << 1) ^ ((remainder >> 9) * 0x537);
        return ((data << 10) | remainder) ^ 0x5412;
    }

    private static void DrawFormat(int mask, bool[,] modules, bool[,] function)
    {
        int size = modules.GetLength(0);
        int bits = FormatBits(mask);
        Func<int, bool> bit = i => ((bits >> i) & 1) != 0;
        for (int i = 0; i <= 5; i++) Set(modules, function, 8, i, bit(i));
        Set(modules, function, 8, 7, bit(6));
        Set(modules, function, 8, 8, bit(7));
        Set(modules, function, 7, 8, bit(8));
        for (int i = 9; i < 15; i++) Set(modules, function, 14 - i, 8, bit(i));
        for (int i = 0; i < 8; i++) Set(modules, function, size - 1 - i, 8, bit(i));
        for (int i = 8; i < 15; i++) Set(modules, function, 8, size - 15 + i, bit(i));
        Set(modules, function, 8, size - 8, true); // the dark module
    }

    // Two columns at a time from the right, zigzagging up and down, skipping the vertical timing column.
    private static void PlaceData(byte[] data, bool[,] modules, bool[,] function)
    {
        int size = modules.GetLength(0);
        int i = 0;
        for (int right = size - 1; right >= 1; right -= 2)
        {
            if (right == 6) right = 5;
            for (int vertical = 0; vertical < size; vertical++)
                for (int j = 0; j < 2; j++)
                {
                    int x = right - j;
                    bool upward = ((right + 1) & 2) == 0;
                    int y = upward ? size - 1 - vertical : vertical;
                    if (function[y, x]) continue;
                    if (i < data.Length * 8) modules[y, x] = ((data[i >> 3] >> (7 - (i & 7))) & 1) != 0;
                    i++; // remainder bits stay light
                }
        }
    }

    private static void ApplyMask(int mask, bool[,] modules, bool[,] function)
    {
        int size = modules.GetLength(0);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                if (function[y, x]) continue;
                bool flip;
                switch (mask)
                {
                    case 0: flip = (x + y) % 2 == 0; break;
                    case 1: flip = y % 2 == 0; break;
                    case 2: flip = x % 3 == 0; break;
                    case 3: flip = (x + y) % 3 == 0; break;
                    case 4: flip = (x / 3 + y / 2) % 2 == 0; break;
                    case 5: flip = x * y % 2 + x * y % 3 == 0; break;
                    case 6: flip = (x * y % 2 + x * y % 3) % 2 == 0; break;
                    default: flip = ((x + y) % 2 + x * y % 3) % 2 == 0; break;
                }
                if (flip) modules[y, x] = !modules[y, x];
            }
    }

    // The standard's four penalty rules; the mask with the lowest score scans best.
    private static int Penalty(bool[,] m)
    {
        int size = m.GetLength(0);
        int penalty = 0;
        for (int pass = 0; pass < 2; pass++)
            for (int a = 0; a < size; a++)
            {
                int run = 1;
                for (int b = 1; b <= size; b++)
                {
                    bool same = b < size && Get(m, pass, a, b) == Get(m, pass, a, b - 1);
                    if (same) { run++; continue; }
                    if (run >= 5) penalty += run - 2;
                    run = 1;
                }
                // 1:1:3:1:1 finder-like pattern with four light modules on one side
                for (int b = 0; b + 11 <= size; b++)
                {
                    bool forward = true, backward = true;
                    for (int k = 0; k < 11; k++)
                    {
                        bool dark = Get(m, pass, a, b + k);
                        if (dark != Finder[k]) forward = false;
                        if (dark != Finder[10 - k]) backward = false;
                    }
                    if (forward) penalty += 40;
                    if (backward) penalty += 40;
                }
            }
        int darkCount = 0;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                if (m[y, x]) darkCount++;
                if (x + 1 < size && y + 1 < size && m[y, x] == m[y, x + 1] && m[y, x] == m[y + 1, x] && m[y, x] == m[y + 1, x + 1]) penalty += 3;
            }
        int total = size * size;
        penalty += Math.Abs(darkCount * 20 - total * 10) / total * 10;
        return penalty;
    }

    private static readonly bool[] Finder = { true, false, true, true, true, false, true, false, false, false, false };

    private static bool Get(bool[,] m, int pass, int a, int b) { return pass == 0 ? m[a, b] : m[b, a]; }
}
