using System;
using System.Buffers.Binary;
using System.IO;
using Microsoft.Xna.Framework.Content;

namespace GameProject {
    /// <summary>
    /// Unpacks compressed content before MonoGame sees it. MonoGame 3.8.7-preview.1 fails to load
    /// it in a browser, and without compression the page would download 50 MB of textures.
    /// </summary>
    public class BrowserContent : ContentManager {
        public BrowserContent(IServiceProvider services, string rootDirectory) : base(services, rootDirectory) { }

        protected override Stream OpenStream(string assetName) {
            byte[] file;
            using (Stream stream = base.OpenStream(assetName)) {
                file = new byte[stream.Length];
                stream.ReadExactly(file);
            }

            if ((file[FlagsIndex] & Lz4Flag) == 0)
                return new MemoryStream(file);

            int size = BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(HeaderSize));
            byte[] unpacked = new byte[HeaderSize + size];
            file.AsSpan(0, HeaderSize).CopyTo(unpacked);
            unpacked[FlagsIndex] &= unchecked((byte)~Lz4Flag);
            BinaryPrimitives.WriteInt32LittleEndian(unpacked.AsSpan(SizeIndex), unpacked.Length);
            Unpack(file.AsSpan(HeaderSize + sizeof(int)), unpacked.AsSpan(HeaderSize));
            return new MemoryStream(unpacked);
        }

        /// <summary>Decodes one LZ4 block.</summary>
        private static void Unpack(ReadOnlySpan<byte> source, Span<byte> target) {
            int s = 0;
            int t = 0;

            while (s < source.Length) {
                int token = source[s++];

                int literals = ReadLength(source, ref s, token >> 4);
                source.Slice(s, literals).CopyTo(target[t..]);
                s += literals;
                t += literals;

                // The last sequence is only literals.
                if (s >= source.Length)
                    break;

                int distance = source[s] | source[s + 1] << 8;
                s += 2;
                int length = ReadLength(source, ref s, token & 0xF) + 4;

                // A match can overlap what it writes, so it grows from what's already there.
                while (length > 0) {
                    int count = Math.Min(length, distance);
                    target.Slice(t - distance, count).CopyTo(target[t..]);
                    t += count;
                    length -= count;
                    distance += count;
                }
            }
        }

        private static int ReadLength(ReadOnlySpan<byte> source, ref int s, int length) {
            if (length < 0xF)
                return length;

            byte more;
            do {
                more = source[s++];
                length += more;
            } while (more == byte.MaxValue);
            return length;
        }

        private const int FlagsIndex = 5;
        private const int SizeIndex = 6;
        private const int HeaderSize = 10;
        private const byte Lz4Flag = 0x40;
    }
}
