namespace ZSCredit_Editor
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.NumberOfTilesBox = new System.Windows.Forms.TextBox();
            this.NumberOfTilesLabel = new System.Windows.Forms.Label();
            this.LinePointerAddressLabel = new System.Windows.Forms.Label();
            this.LinePointerAddressBox = new System.Windows.Forms.TextBox();
            this.TileDataAddressLabel = new System.Windows.Forms.Label();
            this.TileDataAddressBox = new System.Windows.Forms.TextBox();
            this.LineDataAddressLabel = new System.Windows.Forms.Label();
            this.LineDataAddressBox = new System.Windows.Forms.TextBox();
            this.LineDataBankSizeLabel = new System.Windows.Forms.Label();
            this.LineDataBankSizeBox = new System.Windows.Forms.TextBox();
            this.SaveButton = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CancelButton = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // NumberOfTilesBox
            // 
            this.NumberOfTilesBox.Location = new System.Drawing.Point(123, 25);
            this.NumberOfTilesBox.Name = "NumberOfTilesBox";
            this.NumberOfTilesBox.Size = new System.Drawing.Size(45, 20);
            this.NumberOfTilesBox.TabIndex = 4;
            this.NumberOfTilesBox.Text = "160";
            this.toolTip1.SetToolTip(this.NumberOfTilesBox, "This is how many tiles will be read from and saved to ROM.  Set to 160 by defualt" +
        ".");
            // 
            // NumberOfTilesLabel
            // 
            this.NumberOfTilesLabel.AutoSize = true;
            this.NumberOfTilesLabel.Location = new System.Drawing.Point(6, 28);
            this.NumberOfTilesLabel.Name = "NumberOfTilesLabel";
            this.NumberOfTilesLabel.Size = new System.Drawing.Size(80, 13);
            this.NumberOfTilesLabel.TabIndex = 5;
            this.NumberOfTilesLabel.Text = "Number of tiles:";
            this.toolTip1.SetToolTip(this.NumberOfTilesLabel, "This is how many tiles will be read from and saved to ROM.  Set to 160 by defualt" +
        ".");
            // 
            // LinePointerAddressLabel
            // 
            this.LinePointerAddressLabel.AutoSize = true;
            this.LinePointerAddressLabel.Location = new System.Drawing.Point(182, 88);
            this.LinePointerAddressLabel.Name = "LinePointerAddressLabel";
            this.LinePointerAddressLabel.Size = new System.Drawing.Size(121, 13);
            this.LinePointerAddressLabel.TabIndex = 7;
            this.LinePointerAddressLabel.Text = "Line Pointer Address: 0x";
            this.toolTip1.SetToolTip(this.LinePointerAddressLabel, "The PC address in ROM where the line pointers will be written/read from. The defa" +
        "ult is set to 07393D.");
            // 
            // LinePointerAddressBox
            // 
            this.LinePointerAddressBox.Location = new System.Drawing.Point(300, 85);
            this.LinePointerAddressBox.MaxLength = 6;
            this.LinePointerAddressBox.Name = "LinePointerAddressBox";
            this.LinePointerAddressBox.Size = new System.Drawing.Size(45, 20);
            this.LinePointerAddressBox.TabIndex = 8;
            this.LinePointerAddressBox.Text = "07393D";
            this.toolTip1.SetToolTip(this.LinePointerAddressBox, "The PC address in ROM where the line pointers will be written/read from. The defa" +
        "ult is set to 07393D.");
            // 
            // TileDataAddressLabel
            // 
            this.TileDataAddressLabel.AutoSize = true;
            this.TileDataAddressLabel.Location = new System.Drawing.Point(183, 28);
            this.TileDataAddressLabel.Name = "TileDataAddressLabel";
            this.TileDataAddressLabel.Size = new System.Drawing.Size(120, 13);
            this.TileDataAddressLabel.TabIndex = 9;
            this.TileDataAddressLabel.Text = "Tile Data Address:     0x";
            this.toolTip1.SetToolTip(this.TileDataAddressLabel, "The PC address in ROM where the tile data will be written/read from. The default " +
        "is set to 073038.");
            // 
            // TileDataAddressBox
            // 
            this.TileDataAddressBox.Location = new System.Drawing.Point(300, 25);
            this.TileDataAddressBox.MaxLength = 6;
            this.TileDataAddressBox.Name = "TileDataAddressBox";
            this.TileDataAddressBox.Size = new System.Drawing.Size(45, 20);
            this.TileDataAddressBox.TabIndex = 10;
            this.TileDataAddressBox.Text = "073038";
            this.toolTip1.SetToolTip(this.TileDataAddressBox, "The PC address in ROM where the tile data will be written/read from. The default " +
        "is set to 073038.");
            // 
            // LineDataAddressLabel
            // 
            this.LineDataAddressLabel.AutoSize = true;
            this.LineDataAddressLabel.Location = new System.Drawing.Point(183, 57);
            this.LineDataAddressLabel.Name = "LineDataAddressLabel";
            this.LineDataAddressLabel.Size = new System.Drawing.Size(120, 13);
            this.LineDataAddressLabel.TabIndex = 11;
            this.LineDataAddressLabel.Text = "Line Data Address:    0x";
            this.toolTip1.SetToolTip(this.LineDataAddressLabel, "The PC address in ROM where the line data will be written/read from. The default " +
        "is set to 073178.");
            // 
            // LineDataAddressBox
            // 
            this.LineDataAddressBox.Location = new System.Drawing.Point(300, 54);
            this.LineDataAddressBox.MaxLength = 6;
            this.LineDataAddressBox.Name = "LineDataAddressBox";
            this.LineDataAddressBox.Size = new System.Drawing.Size(45, 20);
            this.LineDataAddressBox.TabIndex = 12;
            this.LineDataAddressBox.Text = "073178";
            this.toolTip1.SetToolTip(this.LineDataAddressBox, "The PC address in ROM where the line data will be written/read from. The default " +
        "is set to 073178.");
            // 
            // LineDataBankSizeLabel
            // 
            this.LineDataBankSizeLabel.AutoSize = true;
            this.LineDataBankSizeLabel.Location = new System.Drawing.Point(6, 57);
            this.LineDataBankSizeLabel.Name = "LineDataBankSizeLabel";
            this.LineDataBankSizeLabel.Size = new System.Drawing.Size(121, 13);
            this.LineDataBankSizeLabel.TabIndex = 13;
            this.LineDataBankSizeLabel.Text = "Line Data Bank Size: 0x";
            this.toolTip1.SetToolTip(this.LineDataBankSizeLabel, "This is how much ROM space is allocated to Line Data. The default is set to 07C5");
            // 
            // LineDataBankSizeBox
            // 
            this.LineDataBankSizeBox.Location = new System.Drawing.Point(123, 54);
            this.LineDataBankSizeBox.MaxLength = 4;
            this.LineDataBankSizeBox.Name = "LineDataBankSizeBox";
            this.LineDataBankSizeBox.Size = new System.Drawing.Size(45, 20);
            this.LineDataBankSizeBox.TabIndex = 14;
            this.LineDataBankSizeBox.Text = "07C5";
            this.toolTip1.SetToolTip(this.LineDataBankSizeBox, "This is how much ROM space is allocated to Line Data. The default is set to 07C5");
            // 
            // SaveButton
            // 
            this.SaveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SaveButton.Location = new System.Drawing.Point(332, 199);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(75, 23);
            this.SaveButton.TabIndex = 6;
            this.SaveButton.Text = "Save";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.CancelButton);
            this.groupBox1.Controls.Add(this.LineDataBankSizeBox);
            this.groupBox1.Controls.Add(this.LineDataBankSizeLabel);
            this.groupBox1.Controls.Add(this.LineDataAddressBox);
            this.groupBox1.Controls.Add(this.LineDataAddressLabel);
            this.groupBox1.Controls.Add(this.TileDataAddressBox);
            this.groupBox1.Controls.Add(this.TileDataAddressLabel);
            this.groupBox1.Controls.Add(this.LinePointerAddressBox);
            this.groupBox1.Controls.Add(this.LinePointerAddressLabel);
            this.groupBox1.Controls.Add(this.SaveButton);
            this.groupBox1.Controls.Add(this.NumberOfTilesLabel);
            this.groupBox1.Controls.Add(this.NumberOfTilesBox);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(413, 228);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "WARNING: You should only change these settings if you know what you\'re doing.";
            // 
            // CancelButton
            // 
            this.CancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CancelButton.Location = new System.Drawing.Point(251, 199);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Size = new System.Drawing.Size(75, 23);
            this.CancelButton.TabIndex = 15;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = true;
            this.CancelButton.Click += new System.EventHandler(this.CancelButton_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(9, 111);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(372, 71);
            this.textBox1.TabIndex = 17;
            this.textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 252);
            this.Controls.Add(this.groupBox1);
            this.Name = "SettingsForm";
            this.Text = "Settings";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.TextBox NumberOfTilesBox;
        private System.Windows.Forms.Label NumberOfTilesLabel;
        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.Label LinePointerAddressLabel;
        private System.Windows.Forms.TextBox LinePointerAddressBox;
        private System.Windows.Forms.Label TileDataAddressLabel;
        private System.Windows.Forms.TextBox TileDataAddressBox;
        private System.Windows.Forms.Label LineDataAddressLabel;
        private System.Windows.Forms.TextBox LineDataAddressBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox LineDataBankSizeBox;
        private System.Windows.Forms.Label LineDataBankSizeLabel;
        private System.Windows.Forms.Button CancelButton;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}