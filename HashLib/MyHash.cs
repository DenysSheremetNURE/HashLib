namespace HashLib;

public static class MyHash
{
    // Returns a hash of the given size: 2, 4 or 8 bits.
    public static int Compute(byte[] data, int bits)
    {
        if (bits != 2 && bits != 4 && bits != 8)
            throw new ArgumentException("bits must be 2, 4 or 8");

        // 1. Initial value (any non-zero constant)
        uint h = 0x811C9DC5;

        // 2. Absorb every byte of the message
        foreach (byte b in data)
        {
            h ^= b;                    // mix the byte into the state
            h *= 0x01000193;           // multiply by an odd prime -> spreads bits upward
            h = (h << 5) | (h >> 27);  // rotate left by 5 -> moves high bits down
        }

        // 3. Final mixing, so the last bytes also affect all bits
        h ^= h >> 16;
        h *= 0x85EBCA6B;
        h ^= h >> 13;

        // 4. Fold 32 bits down to 'bits' bits with XOR
        uint mask = (1u << bits) - 1;
        uint result = 0;
        while (h != 0)
        {
            result ^= h & mask;
            h >>= bits;
        }

        return (int)result;
    }
}
