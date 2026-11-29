namespace ZSCredit_Editor
{
    // Tiles Information
    // iiiiiiii vhoopppc
    // i = tile index
    // v - vertical flip
    // h - horizontal flip
    // p - palette
    // o - on top?
    // c - the 9th(and most significant) bit of the character number for this sprite.
    public class Tile
    {
        public ushort ID = 0;
        public bool MirrorX = false;
        public bool MirrorY = false;
        public bool OnTop = false;
        public byte Palette = 4;
        public byte Byte1 = 0;
        public byte Byte2 = 0;

        /// <summary>
        ///     Initializes a new instance of the <see cref="Tile"/> class.
        /// </summary>
        /// <param name="id"> The ID. </param>
        /// <param name="mirror_x"> Whether the tile is mirrored on the X axis. </param>
        /// <param name="mirror_y"> Whether the tile is mirrored on the Y axis. </param>
        /// <param name="onTop"> Whether the tile has the on top priority bit set. </param>
        /// <param name="palette"> The palette. </param>
        public Tile(ushort id, bool mirror_x = false, bool mirror_y = false, bool onTop = false, byte palette = 4)
        {
            this.ID = id;
            this.MirrorX = mirror_x;
            this.MirrorY = mirror_y;
            this.OnTop = onTop;
            this.Palette = palette;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Tile"/> class.
        ///     Tile from game data.
        /// </summary>
        /// <param name="b1"> The first byte. </param>
        /// <param name="b2"> The second byte. </param>
        public Tile(byte b1, byte b2)
        {
            this.ID = (ushort)(((b2 & 0x01) << 8) + b1);
            this.MirrorY = (b2 & 0x80) == 0x80;
            this.MirrorX = (b2 & 0x40) == 0x40;
            this.OnTop = (b2 & 0x10) == 0x10;
            this.Palette = (byte)((b2 >> 2) & 0x07);

            this.Byte1 = b1;
            this.Byte2 = b2;
        }
    }
}
