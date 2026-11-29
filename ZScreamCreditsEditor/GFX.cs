using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace ZSCredit_Editor
{
    public static class GFX
    {
        public static IntPtr AllGFX16Pointer = Marshal.AllocHGlobal((128 * 128) / 2);
        public static Bitmap AllGFXBitmap;

        public static IntPtr CurrentGFX16Pointer = Marshal.AllocHGlobal(3152 * 256);
        public static Bitmap CurrentGFX16Bitmap;

        public static Color[] Pallets = new Color[32];

        public static void loadPalettes(byte[] romData)
        {
            for (int i = 0; i < 32; i++)
            {
                Pallets[i] = getColor((short)((romData[Constants.hud_palettes + 0x40 + (i * 2) + 1] << 8) + romData[Constants.hud_palettes + 0x40 + (i * 2)]));
            }
        }

        public static Color getColor(short c)
        {
            return Color.FromArgb((c & 0x1F) * 8, ((c & 0x3E0) >> 5) * 8, ((c & 0x7C00) >> 10) * 8);
        }

        public static void CreateAllGfxData(byte[] romData)
        {
            byte[] data = new byte[0x2000];
            for (int i = 0; i < 0x2000; i++)
            {
                data[i] = romData[0x70000 + i];
            }

            byte[] newData = new byte[0x4000]; // NEED TO GET THE APPROPRIATE SIZE FOR THAT
            byte[] mask = new byte[] { 0x80, 0x40, 0x20, 0x10, 0x08, 0x04, 0x02, 0x01 };
            int sheetPosition = 0;

            // 8x8 tile
            for (int s = 0; s < 4; s++) // Per Sheet
            {
                for (int j = 0; j < 4; j++) // Per Tile Line Y
                {
                    for (int i = 0; i < 16; i++) // Per Tile Line X
                    {
                        for (int y = 0; y < 8; y++) // Per Pixel Line
                        {
                            byte lineBits0 = data[(y * 2) + (i * 16) + (j * 256) + sheetPosition];
                            byte lineBits1 = data[(y * 2) + (i * 16) + (j * 256) + 1 + sheetPosition];

                            for (int x = 0; x < 4; x++) // Per Pixel X
                            {
                                byte pixdata = 0;
                                byte pixdata2 = 0;

                                if ((lineBits0 & mask[x * 2]) == mask[x * 2])
                                {
                                    pixdata += 1;
                                }

                                if ((lineBits1 & mask[x * 2]) == mask[x * 2])
                                {
                                    pixdata += 2;
                                }

                                if ((lineBits0 & mask[(x * 2) + 1]) == mask[(x * 2) + 1])
                                {
                                    pixdata2 += 1;
                                }

                                if ((lineBits1 & mask[(x * 2) + 1]) == mask[(x * 2) + 1])
                                {
                                    pixdata2 += 2;
                                }

                                newData[(y * 64) + x + (i * 4) + (j * 512) + (s * 2048)] = (byte)((pixdata << 4) | pixdata2);
                            }
                        }
                    }
                }

                sheetPosition += 0x400;
            }

            unsafe
            {
                byte* allgfx16Data = (byte*)AllGFX16Pointer.ToPointer();
                for (int i = 0; i < 0x4000; i++)
                {
                    allgfx16Data[i] = newData[i];
                }
            }
        }
    }
}
