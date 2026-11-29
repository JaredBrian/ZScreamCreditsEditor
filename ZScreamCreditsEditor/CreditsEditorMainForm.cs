using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ZSCredit_Editor
{
    /// <summary>
    ///     The main form.
    /// </summary>
    public partial class CreditsEditorMainForm : Form
    {
        public SettingsForm Settings = new SettingsForm();

        private const int CreditRows = 394;
        private const int LinePointerBankSize = 0x314;

        // The name of the ROM file.
        private string fileName = string.Empty;
        private string fileNameNoExtention = string.Empty;

        // The whole ROM.
        private byte[] ROMData;

        // The board the tiles are placed on.
        private byte[] tilesArray = new byte[CreditRows * 32];

        // The actual tiles themselves, all characters and their available color variants.
        private Tile[] tiles;

        // An array containing the offsets for the data for each line.
        private short[] linePointers = new short[CreditRows];

        private Tile selectedTile = null;
        private bool changedFromForm = false;
        private int selectedhoverTile = -1;
        private int lasthoverTile = -1;
        private int hoverTile = 0;
        private int hoverTileX = 0;
        private int hoverTileY = 0;
        private bool colorFlash = false;
        private int selectedOffset = 0;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CreditsEditorMainForm"/> class.
        /// </summary>
        public CreditsEditorMainForm()
        {
            this.InitializeComponent();

            this.tiles = new Tile[this.Settings.NumberOfTiles];
        }

        /// <summary>
        ///     Sets up the bitmaps on startup.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void Form1_Load(object sender, EventArgs e)
        {
            GFX.AllGFXBitmap = new Bitmap(128, 128, 64, PixelFormat.Format4bppIndexed, GFX.AllGFX16Pointer);
            GFX.CurrentGFX16Bitmap = new Bitmap(256, 3152, 256, PixelFormat.Format8bppIndexed, GFX.CurrentGFX16Pointer);

            for (int i = 0; i < this.tilesArray.Length; i++)
            {
                this.tilesArray[i] = 0x9F;
            }
        }

        /// <summary>
        ///     What happens when the "Open" drop down option is selected.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void OpenROMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            this.tiles = new Tile[this.Settings.NumberOfTiles];
            this.listBox1.Items.Clear();

            this.fileName = openFileDialog.FileName;
            this.fileNameNoExtention = Path.GetFileNameWithoutExtension(this.fileName);

            var fileStream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read);
            this.ROMData = new byte[fileStream.Length];
            fileStream.Read(this.ROMData, 0, (int)fileStream.Length);
            fileStream.Close();
            GFX.CreateAllGfxData(this.ROMData);
            this.pictureBox2.Refresh();
            GFX.loadPalettes(this.ROMData);
            this.palettePicturebox.Refresh();

            for (int i = 0; i < this.tiles.Length; i++)
            {
                this.tiles[i] = new Tile(this.ROMData[this.Settings.TileDataAddress + (i * 2)], this.ROMData[this.Settings.TileDataAddress + (i * 2) + 1]);
                this.listBox1.Items.Add("Tile " + i.ToString());
            }

            for (int i = 0; i < this.linePointers.Length; i++)
            {
                this.linePointers[i] = (short)((this.ROMData[this.Settings.LinePointerAddress + (i * 2) + 1] << 8) + this.ROMData[this.Settings.LinePointerAddress + (i * 2)]);
            }

            ColorPalette cp = GFX.CurrentGFX16Bitmap.Palette;

            for (int i = 0; i < 32; i++)
            {
                if ((i % 4) == 0)
                {
                    cp.Entries[i] = Color.Transparent;
                }
                else
                {
                    cp.Entries[i] = GFX.Pallets[i];
                }
            }

            GFX.CurrentGFX16Bitmap.Palette = cp;
            this.DrawAllLines();
            this.DrawAllTiles();
            this.pictureBox1.Refresh();

            this.saveROMToolStripMenuItem.Enabled = true;
            this.exportDataToolStripMenuItem.Enabled = true;
        }

        /// <summary>
        ///     Draws each line one by one.
        /// </summary>
        private void DrawAllLines()
        {
            int y = 0;
            for (int i = 0; i < this.linePointers.Length; i++)
            {
                // Line format:
                // First byte: The number of blank tiles preceding the text (nbrBlankTiles).
                // If 0xFF the whole line is blank.
                byte nbrBlankTiles = this.ROMData[this.Settings.LineDataAddress + this.linePointers[i]];
                if (nbrBlankTiles == 0xFF)
                {
                    y++;
                    continue;
                }

                // Second byte: How many characters to draw (length).
                int pos = 0;
                int length = (byte)((this.ROMData[this.Settings.LineDataAddress + this.linePointers[i] + 1] / 2) + 1);
                while (length > 0)
                {
                    // Third byte+: The characters themselves (tileid).
                    byte tileid = this.ROMData[this.Settings.LineDataAddress + this.linePointers[i] + 2 + pos];

                    this.tilesArray[nbrBlankTiles + (y * 32)] = tileid;
                    pos++;
                    nbrBlankTiles++;
                    length--;
                }

                y++;
            }
        }

        /// <summary>
        ///     Draw all the tiles in the tile selection window.
        /// </summary>
        private void DrawAllTiles()
        {
            for (int i = 0; i < this.tilesArray.Length; i++)
            {
                byte tileid = this.tilesArray[i];
                if (tileid != 0x9F)
                {
                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                }
            }
        }

        /// <summary>
        ///     Draws an individual tile in the tile selection window based on the given data.
        /// </summary>
        private unsafe void DrawTile(int x, int y, int srcx, int srcy, int pal, bool mirror_x = false, bool mirror_y = false, int sizex = 1, int sizey = 1)
        {
            byte* alltilesData = (byte*)GFX.AllGFX16Pointer.ToPointer();

            byte* ptr = (byte*)GFX.CurrentGFX16Pointer.ToPointer();

            int drawid = srcx + (srcy * 16);
            for (int yl = 0; yl < sizey * 8; yl++)
            {
                for (int xl = 0; xl < (sizex * 8) / 2; xl++)
                {
                    int mx = xl;
                    int my = yl;
                    byte r = 0;

                    if (mirror_x)
                    {
                        mx = (((sizex * 8) / 2) - 1) - xl;
                        r = 1;
                    }

                    if (mirror_y)
                    {
                        my = ((sizey * 8) - 1) - yl;
                    }

                    // Formula information to get tile index position in the array
                    // ((ID / nbrofXtiles) * (imgwidth/2) + (ID - ((ID/16)*16) ))
                    int tx = ((drawid / 16) * 512) + ((drawid - ((drawid / 16) * 16)) * 4);
                    byte pixel = alltilesData[tx + (yl * 64) + xl];

                    // nx,ny = object position, xx,yy = tile position, xl,yl = pixel position
                    int index = x + (y * 256) + ((mx * 2) + (my * 256));
                    if ((pixel & 0x0F) != 0)
                    {
                        ptr[index + r ^ 1] = (byte)((pixel & 0x0F) + (pal * 4));
                    }

                    if (((pixel >> 4) & 0x0F) != 0)
                    {
                        ptr[index + r] = (byte)(((pixel >> 4) & 0x0F) + (pal * 4));
                    }
                }
            }
        }

        private unsafe void ClearItemTile(int x, int y)
        {
            byte* alltilesData = (byte*)GFX.AllGFX16Pointer.ToPointer();
            byte* ptr = (byte*)GFX.CurrentGFX16Pointer.ToPointer();
            byte sizex = 1;
            byte sizey = 1;
            bool mirror_x = false;
            bool mirror_y = false;
            for (int yl = 0; yl < sizey * 8; yl++)
            {
                for (int xl = 0; xl < (sizex * 8) / 2; xl++)
                {
                    int mx = xl;
                    int my = yl;
                    byte r = 0;

                    if (mirror_x)
                    {
                        mx = (((sizex * 8) / 2) - 1) - xl;
                        r = 1;
                    }

                    if (mirror_y)
                    {
                        my = ((sizey * 8) - 1) - yl;
                    }

                    // nx,ny = object position, xx,yy = tile position, xl,yl = pixel position
                    int index = x + (y * 256) + ((mx * 2) + (my * 256));
                    ptr[index + r ^ 1] = 8;
                    ptr[index + r] = 8;
                }
            }
        }

        private void PictureBox2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            if (this.selectedTile != null)
            {
                ColorPalette cp = GFX.AllGFXBitmap.Palette;

                for (int i = 0; i < 4; i++)
                {
                    if (i == 0)
                    {
                        cp.Entries[i] = Color.Transparent;
                    }
                    else
                    {
                        cp.Entries[i] = GFX.Pallets[(this.selectedTile.Palette * 4) + i];
                    }
                }

                GFX.AllGFXBitmap.Palette = cp;
            }

            e.Graphics.DrawImage(GFX.AllGFXBitmap, new Rectangle(0, 0, 256, 256));

            if (this.selectedTile != null)
            {
                int y = this.selectedTile.ID / 16;
                int x = this.selectedTile.ID - (y * 16);
                this.Text = x.ToString() + " , " + y.ToString();
                e.Graphics.DrawRectangle(new Pen(Brushes.GreenYellow, 2), new Rectangle(x * 16, y * 16, 16, 16));
            }
        }

        private void PalettePicturebox_Paint(object sender, PaintEventArgs e)
        {
            if (GFX.Pallets != null)
            {
                int y = 0;
                int x = 0;
                for (int i = 0; i < 32; i++)
                {
                    e.Graphics.FillRectangle(new SolidBrush(GFX.Pallets[i]), new Rectangle(x * 16, y * 16, 16, 16));
                    x++;
                    if (x >= 16)
                    {
                        x = 0;
                        y++;
                    }
                }

                if (this.selectedTile != null)
                {
                    int yy = 0;
                    if (this.selectedTile.Palette >= 4)
                    {
                        yy = 1;
                    }

                    int xx = (this.selectedTile.Palette * 4) - (yy * 16);
                    e.Graphics.DrawRectangle(Pens.GreenYellow, new Rectangle(xx * 16, yy * 16, 16 * 4, 16));
                }
            }
        }

        /// <summary>
        ///     Updates the tile data shown.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.tileIndexTextBox.Text = this.listBox1.SelectedIndex.ToString("X2");
            this.selectedTile = this.tiles[this.listBox1.SelectedIndex];
            this.changedFromForm = true;
            this.tileidTextbox.Text = this.selectedTile.ID.ToString("X2");
            this.paletteTextbox.Text = this.selectedTile.Palette.ToString();
            this.mirrorXCheckbox.Checked = this.selectedTile.MirrorX;
            this.mirrorYCheckbox.Checked = this.selectedTile.MirrorY;
            this.changedFromForm = false;
        }

        /// <summary>
        ///     Called when any of the tile data is changed manually.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void TileidTextbox_TextChanged(object sender, EventArgs e)
        {
            if (this.changedFromForm == false)
            {
            }

            this.palettePicturebox.Refresh();
            this.pictureBox2.Refresh();
        }

        /// <summary>
        ///     Draws the main tilemap window.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            // e.Graphics.Clear(Color.Transparent);
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            e.Graphics.DrawImage(GFX.CurrentGFX16Bitmap, new Rectangle(0, 0, 512, 6304), new Rectangle(0, 0, 256, 3152), GraphicsUnit.Pixel);
            e.Graphics.DrawRectangle(new Pen(Brushes.YellowGreen, 2), new Rectangle(this.hoverTileX * 16, this.hoverTileY * 16, 16, 16));
            if (this.selectedhoverTile != -1)
            {
                int y = this.selectedhoverTile / 32;
                if (this.colorFlash)
                {
                    e.Graphics.FillRectangle(Brushes.BlueViolet, new Rectangle((this.selectedhoverTile - (y * 32)) * 16, y * 16, 16, 16));
                }
            }

            if (this.gridCheckBox.Checked)
            {
                int gridsizeX = 512;
                int gridsizeY = 6304;

                for (int gx = 0; gx < (gridsizeX / 16); gx++)
                {
                    e.Graphics.DrawLine(
                        Constants.ThirdGreenPen,
                        new Point(gx * 16, 0),
                        new Point(gx * 16, gridsizeY));
                }

                for (int gy = 0; gy < ((gridsizeY / 16) + 1); gy++)
                {
                    e.Graphics.DrawLine(
                        Constants.ThirdGreenPen,
                        new Point(0, gy * 16),
                        new Point(gridsizeX, gy * 16));
                }
            }
        }

        /// <summary>
        ///     Updates the position of the hover selection box when the mouse is moved over the main tilemap window.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            this.hoverTileX = e.X / 16;
            this.hoverTileY = e.Y / 16;
            this.hoverTile = this.hoverTileX + (this.hoverTileY * 32);

            if (this.lasthoverTile != this.hoverTile)
            {
                this.pictureBox1.Refresh();
                this.lasthoverTile = this.hoverTile;
            }
        }

        /// <summary>
        ///     Every cursor tick flash the selected tile.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void cursorTimer_Tick(object sender, EventArgs e)
        {
            if (this.selectedhoverTile != -1)
            {
                this.colorFlash = !this.colorFlash;
                this.pictureBox1.Refresh();
            }
        }

        /// <summary>
        ///     Called when the mouse is clicked on the main tilemap window.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            this.pictureBox1.Focus();
            this.selectedhoverTile = this.hoverTile;
            this.colorFlash = true;

            if (e.Button == MouseButtons.Right)
            {
                byte tileid = this.tilesArray[this.selectedhoverTile];

                this.tileIndexTextBox.Text = tileid.ToString("X2");
                this.selectedTile = this.tiles[tileid];
                this.changedFromForm = true;
                this.tileidTextbox.Text = this.selectedTile.ID.ToString("X2");
                this.paletteTextbox.Text = this.selectedTile.Palette.ToString();
                this.mirrorXCheckbox.Checked = this.selectedTile.MirrorX;
                this.mirrorYCheckbox.Checked = this.selectedTile.MirrorY;
                this.changedFromForm = false;
            }
            else if (e.Button == MouseButtons.Middle)
            {
                this.tilesArray[this.selectedhoverTile] = (byte)Array.IndexOf(this.tiles, this.selectedTile);

                this.DrawAllTiles();
            }

            this.pictureBox1.Refresh();
        }

        private void PictureBox1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (this.selectedhoverTile != -1)
            {
                if (e.KeyCode == Keys.ShiftKey)
                {
                    return;
                }

                if (e.KeyCode == Keys.Space)
                {
                    this.tilesArray[this.selectedhoverTile] = 0x9F;
                    int y = this.selectedhoverTile / 32;
                    this.ClearItemTile((this.selectedhoverTile - (y * 32)) * 8, y * 8);

                    if (this.radioButton4.Checked)
                    {
                        if (this.checkBox1.Checked)
                        {
                            this.tilesArray[this.selectedhoverTile + 32] = 0x9F;
                            y = (this.selectedhoverTile + 32) / 32;
                            this.ClearItemTile(((this.selectedhoverTile + 32) - (y * 32)) * 8, y * 8);
                        }
                    }

                    this.selectedhoverTile++;
                    this.pictureBox1.Refresh();

                    return;
                }

                if (e.KeyCode == Keys.Back)
                {
                    this.selectedhoverTile--;

                    this.tilesArray[this.selectedhoverTile] = 0x9F;
                    int y = this.selectedhoverTile / 32;
                    this.ClearItemTile((this.selectedhoverTile - (y * 32)) * 8, y * 8);

                    if (this.checkBox1.Checked)
                    {
                        if (this.radioButton4.Checked)
                        {
                            this.tilesArray[this.selectedhoverTile + 32] = 0x9F;
                            y = (this.selectedhoverTile + 32) / 32;
                            this.ClearItemTile(((this.selectedhoverTile + 32) - (y * 32)) * 8, y * 8);
                        }
                    }

                    this.pictureBox1.Refresh();
                    return;
                }
                else if (e.KeyCode == Keys.Left)
                {
                    this.selectedhoverTile--;

                    this.pictureBox1.Refresh();
                    return;
                }
                else if (e.KeyCode == Keys.Right)
                {
                    this.selectedhoverTile++;

                    this.pictureBox1.Refresh();
                    return;
                }
                else if (e.KeyCode == Keys.Up)
                {
                    this.selectedhoverTile -= 32;

                    this.pictureBox1.Refresh();
                    return;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    this.selectedhoverTile += 32;

                    this.pictureBox1.Refresh();
                    return;
                }

                string keyString = e.KeyCode.ToString().ToLower();
                char keyChar = keyString[0];
                if ((keyString.Length == 2 && keyString[0] == 'd') || keyString.Contains("numpad"))
                {
                    keyChar = keyString[keyString.Length - 1];
                    switch (keyChar)
                    {
                        case '0':
                            this.tilesArray[this.selectedhoverTile] = 83;
                            break;

                        case '1':
                            this.tilesArray[this.selectedhoverTile] = 84;
                            break;

                        case '2':
                            this.tilesArray[this.selectedhoverTile] = 85;
                            break;

                        case '3':
                            this.tilesArray[this.selectedhoverTile] = 86;
                            break;

                        case '4':
                            this.tilesArray[this.selectedhoverTile] = 87;
                            break;

                        case '5':
                            this.tilesArray[this.selectedhoverTile] = 88;
                            break;

                        case '6':
                            this.tilesArray[this.selectedhoverTile] = 89;
                            break;

                        case '7':
                            this.tilesArray[this.selectedhoverTile] = 90;
                            break;

                        case '8':
                            this.tilesArray[this.selectedhoverTile] = 91;
                            break;

                        case '9':
                            this.tilesArray[this.selectedhoverTile] = 92;
                            break;
                    }
                }
                else
                {
                    this.tilesArray[this.selectedhoverTile] = (byte)((keyChar - 97) + this.selectedOffset);
                }

                int i = this.selectedhoverTile;
                byte tileid = this.tilesArray[i];
                if (tileid != 0x9F)
                {
                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                }

                if (this.radioButton4.Checked)
                {
                    if (this.checkBox1.Checked)
                    {
                        int offset5 = int.Parse(this.textBox5.Text);
                        if ((keyString.Length == 2 && keyString[0] == 'd') || keyString.Contains("numpad"))
                        {
                            keyChar = keyString[keyString.Length - 1];
                            switch (keyChar)
                            {
                                case '0':
                                    this.tilesArray[this.selectedhoverTile + 32] = 121;
                                    break;

                                case '1':
                                    this.tilesArray[this.selectedhoverTile + 32] = 122;
                                    break;

                                case '2':
                                    this.tilesArray[this.selectedhoverTile + 32] = 123;
                                    break;

                                case '3':
                                    this.tilesArray[this.selectedhoverTile + 32] = 124;
                                    break;

                                case '4':
                                    this.tilesArray[this.selectedhoverTile + 32] = 125;
                                    break;

                                case '5':
                                    this.tilesArray[this.selectedhoverTile + 32] = 126;
                                    break;

                                case '6':
                                    this.tilesArray[this.selectedhoverTile + 32] = 127;
                                    break;

                                case '7':
                                    this.tilesArray[this.selectedhoverTile + 32] = 128;
                                    break;

                                case '8':
                                    this.tilesArray[this.selectedhoverTile + 32] = 129;
                                    break;

                                case '9':
                                    this.tilesArray[this.selectedhoverTile + 32] = 130;
                                    break;
                            }
                        }
                        else
                        {
                            this.tilesArray[this.selectedhoverTile + 32] = (byte)((keyChar - 97) + offset5);
                        }

                        i = this.selectedhoverTile + 32;
                        tileid = this.tilesArray[i];
                        if (tileid != 0x9F)
                        {
                            int ypos = this.tiles[tileid].ID / 16;
                            int y = i / 32;
                            this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                            this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                        }
                    }
                }

                // This is bad but i'm lazy, hardcoded some characters: ' ! . - ,
                if (e.KeyCode == Keys.OemQuotes)
                {
                    this.tilesArray[this.selectedhoverTile] = 119;
                    i = this.selectedhoverTile;
                    tileid = this.tilesArray[i];

                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);

                    if (this.checkBox1.Checked)
                    {
                        this.tilesArray[this.selectedhoverTile + 32] = 0x9F;
                        y = (this.selectedhoverTile + 32) / 32;
                        this.ClearItemTile(((this.selectedhoverTile + 32) - (y * 32)) * 8, y * 8);
                    }
                }
                else if (e.KeyCode == Keys.D1 && e.Modifiers == Keys.Shift)
                {
                    this.tilesArray[this.selectedhoverTile] = 120;
                    i = this.selectedhoverTile;
                    tileid = this.tilesArray[i];

                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);

                    if (this.checkBox1.Checked)
                    {
                        int offset5 = int.Parse(this.textBox5.Text);
                        this.tilesArray[this.selectedhoverTile + 32] = 158;
                        i = this.selectedhoverTile + 32;
                        tileid = this.tilesArray[i];

                        ypos = this.tiles[tileid].ID / 16;
                        y = i / 32;

                        this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                        this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                    }
                }
                else if (e.KeyCode == Keys.OemPeriod)
                {
                    if (this.radioButton3.Checked)
                    {
                        this.tilesArray[this.selectedhoverTile] = 82;
                    }
                    else if (this.radioButton4.Checked)
                    {
                        if (this.checkBox1.Checked)
                        {
                            this.tilesArray[this.selectedhoverTile] = 0x9F;
                        }
                        else
                        {
                            this.tilesArray[this.selectedhoverTile] = 55;
                        }
                    }
                    else
                    {
                        this.tilesArray[this.selectedhoverTile] = 55;
                    }

                    i = this.selectedhoverTile;
                    tileid = this.tilesArray[i];

                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);

                    if (this.radioButton4.Checked)
                    {
                        if (this.checkBox1.Checked)
                        {
                            this.tilesArray[this.selectedhoverTile + 32] = 55;
                            i = this.selectedhoverTile + 32;
                            tileid = this.tilesArray[i];
                            ypos = this.tiles[tileid].ID / 16;
                            y = i / 32;
                            this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                            this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                        }
                    }
                }
                else if (e.KeyCode == Keys.OemMinus)
                {
                    this.tilesArray[this.selectedhoverTile] = 54;

                    i = this.selectedhoverTile;
                    tileid = this.tilesArray[i];

                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                }
                else if (e.KeyCode == Keys.Oemcomma)
                {
                    this.tilesArray[this.selectedhoverTile] = 52;
                    i = this.selectedhoverTile;
                    tileid = this.tilesArray[i];

                    int ypos = this.tiles[tileid].ID / 16;
                    int y = i / 32;

                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);

                    this.tilesArray[this.selectedhoverTile + 32] = 53;
                    i = this.selectedhoverTile + 32;
                    tileid = this.tilesArray[i];
                    ypos = this.tiles[tileid].ID / 16;
                    y = i / 32;
                    this.ClearItemTile((i - (y * 32)) * 8, y * 8);
                    this.DrawTile((i - (y * 32)) * 8, y * 8, this.tiles[tileid].ID - (ypos * 16), ypos, this.tiles[tileid].Palette);
                }

                /* drawalltiles(); */
                this.selectedhoverTile++;
            }

            this.pictureBox1.Refresh();
        }

        /// <summary>
        ///     Called when one of the "Set" radio buttons are selected.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.radioButton1.Checked == true)
            {
                this.selectedOffset = int.Parse(this.textBox1.Text);
            }
            else if (this.radioButton2.Checked == true)
            {
                this.selectedOffset = int.Parse(this.textBox2.Text);
            }
            else if (this.radioButton3.Checked == true)
            {
                this.selectedOffset = int.Parse(this.textBox3.Text);
            }
            else if (this.radioButton4.Checked == true)
            {
                this.selectedOffset = int.Parse(this.textBox4.Text);
            }
            else if (this.radioButton5.Checked == true)
            {
                this.selectedOffset = int.Parse(this.textBox5.Text);
            }
            else
            {
                MessageBox.Show("Lol what? How did you get here?");
            }
        }

        /// <summary>
        ///     Takes an array of bytes and splits into several list of the given size.
        /// </summary>
        /// <param name="array"> The array to split. </param>
        /// <param name="size"> The size of each list to return. </param>
        /// <returns> A list of lists of bytes. </returns>
        private IEnumerable<IEnumerable<byte>> SplitArray(byte[] array, int size)
        {
            for (var i = 0; i < (array.Length / size) + 1; i++)
            {
                yield return array.Skip(i * size).Take(size);
            }
        }

        /// <summary>
        ///     Called when the "Save" drop down option is selected.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void SaveROMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Copy the ROM data into a temporary array so we can revert the changes if there is a problem.
            byte[] tempROMData = new byte[this.ROMData.Length];
            this.ROMData.CopyTo(tempROMData, 0);

            var splitTileArrays = this.SplitArray(this.tilesArray, 32);
            var splitTileList = splitTileArrays.ToList();

            // Remove the last one because it will show up as a list of 0.
            splitTileList.RemoveAt(splitTileList.Count() - 1);

            // Parse the tilesArray into seperate LineData objects that calculate other needed values.
            var lines = new List<LineData>();
            for (int i = 0; i < splitTileList.Count(); i++)
            {
                LineData line = new LineData(i, splitTileList[i].ToArray());
                lines.Add(line);
                Console.WriteLine(line.ToString());
            }

            // Calculate the pointer for each line and write their data.
            int pointerPosition = 0;
            List<short> linePointers = new List<short>();
            List<LineData> uniqueLines = new List<LineData>();
            for (int i = 0; i < lines.Count(); i++)
            {
                // Check to see if we already have a line that is the same and use that one's pointer and data instead.
                bool found = false;
                int index = 0;
                foreach (var line in uniqueLines)
                {
                    if (lines[i].Compare(line))
                    {
                        found = true;
                        break;
                    }

                    index++;
                }

                if (found)
                {
                    lines[i].Pointer = uniqueLines[index].Pointer;
                    linePointers.Add(lines[i].Pointer.Value);

                    continue;
                }

                uniqueLines.Add(lines[i]);

                lines[i].Pointer = (short)pointerPosition;
                linePointers.Add(lines[i].Pointer.Value);

                tempROMData[pointerPosition + this.Settings.LineDataAddress] = (byte)lines[i].NumberOfBlankTiles;
                pointerPosition++;

                // Don't write the number of tiles byte if the line was blank.
                if (lines[i].NumberOfTiles > 0)
                {
                    tempROMData[pointerPosition + this.Settings.LineDataAddress] = (byte)lines[i].NumberOfTiles;
                    pointerPosition++;
                }

                foreach (var tile in lines[i].Tiles)
                {
                    tempROMData[pointerPosition + this.Settings.LineDataAddress] = tile;
                    pointerPosition++;
                }
            }

            // Write all of the line pointers.
            int address = this.Settings.LinePointerAddress;
            for (int i = 0; i < linePointers.Count(); i++)
            {
                short linePointer = linePointers[i];
                tempROMData[address] = (byte)(linePointer & 0xFF);
                address += 1;
                tempROMData[address] = (byte)((linePointer >> 8) & 0xFF);
                address += 1;

                Console.WriteLine(linePointer.ToString("X4"));

                int pointerCount = address - this.Settings.LinePointerAddress;
                if (pointerCount > LinePointerBankSize)
                {
                    MessageBox.Show("Too many credit pointers!\n" + pointerCount + " bytes out of: " + LinePointerBankSize + " used.\nThis error should be impossible right now.");

                    return;
                }
            }

            Console.WriteLine("Total pointer ammount: " + linePointers.Count().ToString());

            // Make sure we don't have too much data.
            if (pointerPosition > this.Settings.LineDataBankSize)
            {
                MessageBox.Show("Too much credit data!\n" + pointerPosition + " out of: " + this.Settings.LineDataBankSize + " used.");

                return;
            }

            Console.WriteLine(pointerPosition + " out of: " + this.Settings.LineDataBankSize + " used.");

            // Actually write to ROM.
            this.ROMData = tempROMData;

            FileStream fileStream = new FileStream(this.fileName, FileMode.OpenOrCreate, FileAccess.Write);
            fileStream.Write(tempROMData, 0, tempROMData.Length);
            fileStream.Close();
        }

        private void gridCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            this.pictureBox1.Refresh();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Settings.OpenForm();
        }

        /// <summary>
        ///     Called when the "ExportData" drop down option is selected.
        /// </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="e"> The Event Args. </param>
        private void exportDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<byte> lineDataList = new List<byte>();

            var splitTileArrays = this.SplitArray(this.tilesArray, 32);
            var splitTileList = splitTileArrays.ToList();

            // Remove the last one because it will show up as a list of 0.
            splitTileList.RemoveAt(splitTileList.Count() - 1);

            // Parse the tilesArray into seperate LineData objects that calculate other needed values.
            var lines = new List<LineData>();
            for (int i = 0; i < splitTileList.Count(); i++)
            {
                LineData line = new LineData(i, splitTileList[i].ToArray());
                lines.Add(line);
            }

            // Calculate the pointer for each line and write their data.
            int pointerPosition = 0;
            List<short> linePointers = new List<short>();
            List<LineData> uniqueLines = new List<LineData>();
            for (int i = 0; i < lines.Count(); i++)
            {
                // Check to see if we already have a line that is the same and use that one's pointer and data instead.
                bool found = false;
                int index = 0;
                foreach (var line in uniqueLines)
                {
                    if (lines[i].Compare(line))
                    {
                        found = true;
                        break;
                    }

                    index++;
                }

                if (found)
                {
                    lines[i].Pointer = uniqueLines[index].Pointer;
                    linePointers.Add(lines[i].Pointer.Value);

                    continue;
                }

                uniqueLines.Add(lines[i]);

                lines[i].Pointer = (short)pointerPosition;
                linePointers.Add(lines[i].Pointer.Value);

                lineDataList.Add((byte)lines[i].NumberOfBlankTiles);
                pointerPosition++;

                // Don't write the number of tiles byte if the line was blank.
                if (lines[i].NumberOfTiles > 0)
                {
                    lineDataList.Add((byte)lines[i].NumberOfTiles);
                    pointerPosition++;
                }

                foreach (var tile in lines[i].Tiles)
                {
                    lineDataList.Add(tile);
                    pointerPosition++;
                }
            }

            byte[] linePointerArray = new byte[linePointers.Count() * 2];

            // Write all of the line pointers.
            int address = 0;
            for (int i = 0; i < linePointers.Count(); i++)
            {
                short linePointer = linePointers[i];
                linePointerArray[address] = (byte)(linePointer & 0xFF);
                address += 1;
                linePointerArray[address] = (byte)((linePointer >> 8) & 0xFF);
                address += 1;
            }

            byte[] lineDataArray = lineDataList.ToArray();

            // Write out the line data .bin file.
            FileStream fileStream = new FileStream(this.fileNameNoExtention + "_LineData.bin", FileMode.OpenOrCreate, FileAccess.Write);
            fileStream.Write(lineDataArray, 0, lineDataArray.Length);
            fileStream.Close();

            // Write out the line pointer .bin file.
            fileStream = new FileStream(this.fileNameNoExtention + "_LinePointers.bin", FileMode.OpenOrCreate, FileAccess.Write);
            fileStream.Write(linePointerArray, 0, linePointerArray.Length);
            fileStream.Close();

            Console.WriteLine("Successfully exported the credits data to: " + this.fileNameNoExtention + "_LineData.bin and " + this.fileNameNoExtention + "_LinePointers.bin");
        }
    }
}
