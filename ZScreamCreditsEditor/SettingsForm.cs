using System;
using System.Windows.Forms;

namespace ZSCredit_Editor
{
    /// <summary>
    ///     Form for all of the settings.
    /// </summary>
    public partial class SettingsForm : Form
    {
        public int NumberOfTiles = 160;
        public int LineDataBankSize = 0x7C5;

        public int TileDataAddress = 0x73038;
        public int LineDataAddress = 0x73178;
        public int LinePointerAddress = 0x7393D;

        public SettingsForm()
        {
            this.InitializeComponent();

            this.NumberOfTilesBox.Text = this.NumberOfTiles.ToString();
            this.LineDataBankSizeBox.Text = this.LineDataBankSize.ToString("X2");

            this.TileDataAddressBox.Text = this.TileDataAddress.ToString("X2");
            this.LineDataAddressBox.Text = this.LineDataAddress.ToString("X2");
            this.LinePointerAddressBox.Text = this.LinePointerAddress.ToString("X2");
        }

        public void OpenForm()
        {
            this.NumberOfTilesBox.Text = this.NumberOfTiles.ToString();
            this.LineDataBankSizeBox.Text = this.LineDataBankSize.ToString("X2");

            this.TileDataAddressBox.Text = this.TileDataAddress.ToString("X2");
            this.LineDataAddressBox.Text = this.LineDataAddress.ToString("X2");
            this.LinePointerAddressBox.Text = this.LinePointerAddress.ToString("X2");

            this.ShowDialog();
        }

        /// <summary>
        ///     Overides what happens when you close the form.
        /// </summary>
        /// <param name="e">The event args. </param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.WindowsShutDown)
            {
                return;
            }

            this.Hide();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            this.NumberOfTiles = Convert.ToInt32(this.NumberOfTilesBox.Text);
            this.LineDataBankSize = Convert.ToInt32(this.LineDataBankSizeBox.Text, 16);

            this.TileDataAddress = Convert.ToInt32(this.TileDataAddressBox.Text, 16);
            this.LineDataAddress = Convert.ToInt32(this.LineDataAddressBox.Text, 16);
            this.LinePointerAddress = Convert.ToInt32(this.LinePointerAddressBox.Text, 16);

            this.Hide();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
