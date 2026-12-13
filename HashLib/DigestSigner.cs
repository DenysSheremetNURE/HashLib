using System.Globalization;
using System.Numerics;
using RSAGen;

namespace HashLib;

public static class DigestSigner
{
    // signature = m^d mod n (private key)
    public static BigInteger Sign(int digest, RsaPrivateKey key)
    {
        return BigInteger.ModPow(PadDigest(digest), key.D, key.N);
    }

    // valid if signature^e mod n == m (public key)
    public static bool Verify(int digest, BigInteger signature, RsaPublicKey key)
    {
        return BigInteger.ModPow(signature, key.E, key.N) == PadDigest(digest);
    }

    // (idea from PKCS#1 v1.5)
    private static BigInteger PadDigest(int digest)
    {
        byte[] block = new byte[32];
        block[0] = 0x01;
        for (int i = 1; i < 30; i++) block[i] = 0xFF;
        block[30] = 0x00;
        block[31] = (byte)digest;
        return new BigInteger(block, isUnsigned: true, isBigEndian: true);
    }

    // Keys are saved to a file
    public static void SaveKeys(RsaKeyPair keys, string path)
    {
        File.WriteAllLines(path, new[] { ToHex(keys.N), ToHex(keys.E), ToHex(keys.D) });
    }

    public static RsaKeyPair LoadKeys(string path)
    {
        string[] lines = File.ReadAllLines(path);
        BigInteger n = FromHex(lines[0]), e = FromHex(lines[1]), d = FromHex(lines[2]);
        return new RsaKeyPair(0, 0, n, 0, e, d); // p, q, phi are not needed after generation
    }

    public static string ToHex(BigInteger value) => value.ToString("X");

    // leading zero so the number is parsed as positive
    public static BigInteger FromHex(string hex) => BigInteger.Parse("0" + hex.Trim(), NumberStyles.HexNumber);
}