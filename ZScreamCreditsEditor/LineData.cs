using System.Collections.Generic;

namespace ZSCredit_Editor
{
    public class LineData
    {
        /// <summary>
        ///     Gets the unique ID of the line.
        /// </summary>
        public int ID { get; internal set; } = 0;

        /// <summary>
        ///     Gets the number of blank tiles preceding the actual message.
        /// </summary>
        public int NumberOfBlankTiles { get; internal set; } = 0;

        /// <summary>
        ///     Gets the number of actual characters *2 -1.
        /// </summary>
        public int NumberOfTiles { get; internal set; } = 0;

        /// <summary>
        ///     Gets the array of characters.
        /// </summary>
        public byte[] Tiles { get; internal set; } = new byte[32];

        /// <summary>
        ///     Gets or sets the pointer for the line. Will be set after all the duplicate lines have been removed.
        /// </summary>
        public short? Pointer { get; set; } = null;

        public LineData(int id, byte[] tiles)
        {
            this.ID = id;

            // Count the number of blank tiles preceeding the actual characters.
            int blankTiles = 0;
            foreach (var tile in tiles)
            {
                if (tile != 0x9F)
                {
                    break;
                }

                blankTiles += 1;
            }

            // If the whole line was blank just set the number of blank tiles to 0xFF.
            if (blankTiles >= 32)
            {
                this.NumberOfBlankTiles = 0xFF;
                this.NumberOfTiles = 0;
                this.Tiles = new byte[0];

                return;
            }

            // Add the characters to a temporary list
            this.NumberOfBlankTiles = blankTiles;
            var characters = new List<byte>();
            for (int i = blankTiles; i < 32; i++)
            {
                var tile = tiles[i];
                characters.Add(tile);
            }

            // And then remove the blank ones off the end of the list.
            List<byte> charactersCut = characters;
            for (int i = charactersCut.Count - 1; i >= 0; i--)
            {
                if (charactersCut[i] == 0x9F)
                {
                    charactersCut.RemoveAt(charactersCut.Count - 1);
                }
                else
                {
                    break;
                }
            }

            this.NumberOfTiles = (charactersCut.Count * 2) - 1;
            this.Tiles = charactersCut.ToArray();
        }

        /// <summary>
        ///     Compares 2 lines to determin whether they contain the same data or not.
        /// </summary>
        /// <param name="compare"> The LineData to compare to. </param>
        /// <returns> True if they are the same. False if not. </returns>
        public bool Compare(LineData compare)
        {
            bool areTheSame = true;
            if (this.NumberOfBlankTiles == compare.NumberOfBlankTiles && this.NumberOfTiles == compare.NumberOfTiles && this.Tiles.Length == compare.Tiles.Length)
            {
                for (int i = 0; i < this.Tiles.Length; i++)
                {
                    if (this.Tiles[i] != compare.Tiles[i])
                    {
                        areTheSame = false;
                    }
                }
            }
            else
            {
                areTheSame = false;
            }

            return areTheSame;
        }

        /// <summary>
        ///     Prints out the data of the line.
        /// </summary>
        /// <returns> A string. </returns>
        public override string ToString()
        {
            string tileString = string.Empty;
            foreach (var tile in this.Tiles)
            {
                tileString += tile.ToString() + " ";
            }

            string temp = "\nID: " + this.ID.ToString() + " "
                + "\nBlank Tiles: " + this.NumberOfBlankTiles.ToString("X2") + " "
                + "\nNumber of tiles: " + this.NumberOfTiles.ToString("X2") + " "
                + "\nTiles: " + tileString;
            return temp;
        }
    }
}
