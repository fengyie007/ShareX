#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using System.IO;
using System.IO.Compression;
using System.Text;

namespace ShareX.HelpersLib
{
    public static class BrotliQRDecoder
    {
        private static readonly byte[] Magic = { 0x42, 0x52, 0x51, 0x52, 0x01 };

        public static bool HasBrotliMagic(byte[] bytes)
        {
            return bytes != null && bytes.Length > 5 &&
                   bytes[0] == 0x42 && bytes[1] == 0x52 &&
                   bytes[2] == 0x51 && bytes[3] == 0x52 &&
                   bytes[4] == 0x01;
        }

        public static string Decode(byte[] rawBytes)
        {
            if (rawBytes == null || rawBytes.Length == 0)
            {
                return null;
            }

            if (HasBrotliMagic(rawBytes))
            {
                byte[] compressed = new byte[rawBytes.Length - Magic.Length];
                System.Array.Copy(rawBytes, Magic.Length, compressed, 0, compressed.Length);

                using MemoryStream compressedStream = new MemoryStream(compressed);
                using BrotliStream brotliStream = new BrotliStream(compressedStream, CompressionMode.Decompress);
                using MemoryStream decompressedStream = new MemoryStream();

                brotliStream.CopyTo(decompressedStream);

                return Encoding.UTF8.GetString(decompressedStream.ToArray());
            }

            return Encoding.UTF8.GetString(rawBytes);
        }
    }
}
