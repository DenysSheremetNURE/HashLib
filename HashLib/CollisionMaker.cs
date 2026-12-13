using System.Text;

namespace HashLib;

public static class CollisionMaker
{
    private const int MaxAttempts = 1_000_000;

    // Takes an already edited file and adds "invisible" data to it,
    // trying different values until its hash equals targetHash.
    public static byte[] Make(byte[] modified, string extension, int targetHash, int bits, out int attempts)
    {
        for (int counter = 0; counter < MaxAttempts; counter++)
        {
            byte[] candidate = AddInvisibleData(modified, extension, counter);

            if (MyHash.Compute(candidate, bits) == targetHash)
            {
                attempts = counter + 1;
                return candidate;
            }
        }

        throw new InvalidOperationException("Collision not found");
    }

    // Each file type has its own place where extra bytes are ignored by programs that open it.
    private static byte[] AddInvisibleData(byte[] data, string extension, int counter)
    {
        switch (extension.ToLower())
        {
            case ".docx":
                // docx is a zip archive; the zip format has a comment field that Word ignores
                return SetZipComment(data, "c" + counter);

            case ".png":
            case ".jpg":
                // image viewers stop reading at the end marker (IEND for png), the tail is ignored
                return Append(data, BitConverter.GetBytes(counter));

            default:
                // source code: add a comment line at the end
                return Append(data, Encoding.UTF8.GetBytes("\n// " + counter));
        }
    }

    private static byte[] Append(byte[] data, byte[] tail)
    {
        byte[] result = new byte[data.Length + tail.Length];
        Array.Copy(data, result, data.Length);
        Array.Copy(tail, 0, result, data.Length, tail.Length);
        return result;
    }

    // Zip ends with the "End of central directory" record (EOCD):
    // signature 50 4B 05 06, then 16 bytes of data, then 2 bytes = comment length, then the comment.
    private static byte[] SetZipComment(byte[] zip, string comment)
    {
        int eocd = FindEocd(zip);
        byte[] commentBytes = Encoding.ASCII.GetBytes(comment);

        int headerLength = 20; // EOCD without the comment-length field
        byte[] result = new byte[eocd + headerLength + 2 + commentBytes.Length];

        Array.Copy(zip, result, eocd + headerLength);                     // everything before comment length
        result[eocd + headerLength] = (byte)(commentBytes.Length & 0xFF);  // low byte of length
        result[eocd + headerLength + 1] = (byte)(commentBytes.Length >> 8); // high byte of length
        Array.Copy(commentBytes, 0, result, eocd + headerLength + 2, commentBytes.Length);

        return result;
    }

    private static int FindEocd(byte[] zip)
    {
        // search backwards, EOCD is at least 22 bytes from the end
        for (int i = zip.Length - 22; i >= 0; i--)
        {
            if (zip[i] == 0x50 && zip[i + 1] == 0x4B && zip[i + 2] == 0x05 && zip[i + 3] == 0x06)
                return i;
        }

        throw new InvalidDataException("Not a zip file (docx)");
    }
}
