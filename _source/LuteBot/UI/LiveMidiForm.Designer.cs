namespace LuteBot.UI
{
    partial class LiveMidiForm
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
            this.deviceLabel = new System.Windows.Forms.Label();
            this.deviceBox = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.connectButton = new System.Windows.Forms.Button();
            this.instrumentLabel = new System.Windows.Forms.Label();
            this.instrumentBox = new System.Windows.Forms.ComboBox();
            this.octaveLabel = new System.Windows.Forms.Label();
            this.octaveNumeric = new System.Windows.Forms.NumericUpDown();
            this.delayLabel = new System.Windows.Forms.Label();
            this.delayNumeric = new System.Windows.Forms.NumericUpDown();
            this.consoleKeyLabel = new System.Windows.Forms.Label();
            this.consoleKeyBox = new System.Windows.Forms.ComboBox();
            this.setupKeyButton = new System.Windows.Forms.Button();
            this.foldCheckBox = new System.Windows.Forms.CheckBox();
            this.startupCheckBox = new System.Windows.Forms.CheckBox();
            this.statusGroupBox = new System.Windows.Forms.GroupBox();
            this.deviceTitleLabel = new System.Windows.Forms.Label();
            this.deviceStatusLabel = new System.Windows.Forms.Label();
            this.gameTitleLabel = new System.Windows.Forms.Label();
            this.gameStatusLabel = new System.Windows.Forms.Label();
            this.consoleTitleLabel = new System.Windows.Forms.Label();
            this.consoleStatusLabel = new System.Windows.Forms.Label();
            this.lastKeyTitleLabel = new System.Windows.Forms.Label();
            this.lastKeyLabel = new System.Windows.Forms.Label();
            this.testButton = new System.Windows.Forms.Button();
            this.statusTimer = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.octaveNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.delayNumeric)).BeginInit();
            this.statusGroupBox.SuspendLayout();
            this.SuspendLayout();
            //
            // deviceLabel
            //
            this.deviceLabel.AutoSize = true;
            this.deviceLabel.Location = new System.Drawing.Point(12, 16);
            this.deviceLabel.Name = "deviceLabel";
            this.deviceLabel.Size = new System.Drawing.Size(72, 15);
            this.deviceLabel.TabIndex = 0;
            this.deviceLabel.Text = "MIDI device:";
            //
            // deviceBox
            //
            this.deviceBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.deviceBox.FormattingEnabled = true;
            this.deviceBox.Location = new System.Drawing.Point(150, 12);
            this.deviceBox.Name = "deviceBox";
            this.deviceBox.Size = new System.Drawing.Size(210, 23);
            this.deviceBox.TabIndex = 1;
            //
            // refreshButton
            //
            this.refreshButton.Location = new System.Drawing.Point(366, 11);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(106, 25);
            this.refreshButton.TabIndex = 2;
            this.refreshButton.Text = "Refresh";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            //
            // instrumentLabel
            //
            this.instrumentLabel.AutoSize = true;
            this.instrumentLabel.Location = new System.Drawing.Point(12, 49);
            this.instrumentLabel.Name = "instrumentLabel";
            this.instrumentLabel.Size = new System.Drawing.Size(68, 15);
            this.instrumentLabel.TabIndex = 3;
            this.instrumentLabel.Text = "Instrument:";
            //
            // instrumentBox
            //
            this.instrumentBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.instrumentBox.FormattingEnabled = true;
            this.instrumentBox.Location = new System.Drawing.Point(150, 45);
            this.instrumentBox.Name = "instrumentBox";
            this.instrumentBox.Size = new System.Drawing.Size(210, 23);
            this.instrumentBox.TabIndex = 4;
            this.toolTip.SetToolTip(this.instrumentBox, "Choose the instrument you are holding in the game");
            this.instrumentBox.SelectedIndexChanged += new System.EventHandler(this.Setting_Changed);
            //
            // octaveLabel
            //
            this.octaveLabel.AutoSize = true;
            this.octaveLabel.Location = new System.Drawing.Point(12, 82);
            this.octaveLabel.Name = "octaveLabel";
            this.octaveLabel.Size = new System.Drawing.Size(72, 15);
            this.octaveLabel.TabIndex = 5;
            this.octaveLabel.Text = "Octave shift:";
            //
            // octaveNumeric
            //
            this.octaveNumeric.Location = new System.Drawing.Point(150, 78);
            this.octaveNumeric.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.octaveNumeric.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            -2147483648});
            this.octaveNumeric.Name = "octaveNumeric";
            this.octaveNumeric.Size = new System.Drawing.Size(60, 23);
            this.octaveNumeric.TabIndex = 6;
            this.octaveNumeric.ValueChanged += new System.EventHandler(this.Setting_Changed);
            //
            // delayLabel
            //
            this.delayLabel.AutoSize = true;
            this.delayLabel.Location = new System.Drawing.Point(12, 115);
            this.delayLabel.Name = "delayLabel";
            this.delayLabel.Size = new System.Drawing.Size(122, 15);
            this.delayLabel.TabIndex = 7;
            this.delayLabel.Text = "Note cooldown (ms):";
            //
            // delayNumeric
            //
            this.delayNumeric.Location = new System.Drawing.Point(150, 111);
            this.delayNumeric.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.delayNumeric.Name = "delayNumeric";
            this.delayNumeric.Size = new System.Drawing.Size(60, 23);
            this.delayNumeric.TabIndex = 8;
            this.toolTip.SetToolTip(this.delayNumeric, "Lower plays chords tighter.  Raise it if notes go missing in the game");
            this.delayNumeric.ValueChanged += new System.EventHandler(this.Setting_Changed);
            //
            // consoleKeyLabel
            //
            this.consoleKeyLabel.AutoSize = true;
            this.consoleKeyLabel.Location = new System.Drawing.Point(12, 148);
            this.consoleKeyLabel.Name = "consoleKeyLabel";
            this.consoleKeyLabel.Size = new System.Drawing.Size(128, 15);
            this.consoleKeyLabel.TabIndex = 9;
            this.consoleKeyLabel.Text = "Mordhau console key:";
            //
            // consoleKeyBox
            //
            this.consoleKeyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.consoleKeyBox.FormattingEnabled = true;
            this.consoleKeyBox.Location = new System.Drawing.Point(150, 144);
            this.consoleKeyBox.Name = "consoleKeyBox";
            this.consoleKeyBox.Size = new System.Drawing.Size(120, 23);
            this.consoleKeyBox.TabIndex = 10;
            this.toolTip.SetToolTip(this.consoleKeyBox, "LuteBot plays notes through the game\'s console, so this key has to open it");
            this.consoleKeyBox.SelectedIndexChanged += new System.EventHandler(this.Setting_Changed);
            //
            // setupKeyButton
            //
            this.setupKeyButton.Location = new System.Drawing.Point(276, 143);
            this.setupKeyButton.Name = "setupKeyButton";
            this.setupKeyButton.Size = new System.Drawing.Size(196, 25);
            this.setupKeyButton.TabIndex = 11;
            this.setupKeyButton.Text = "Set up this key in Mordhau...";
            this.setupKeyButton.UseVisualStyleBackColor = true;
            this.setupKeyButton.Click += new System.EventHandler(this.setupKeyButton_Click);
            //
            // foldCheckBox
            //
            this.foldCheckBox.AutoSize = true;
            this.foldCheckBox.Location = new System.Drawing.Point(15, 180);
            this.foldCheckBox.Name = "foldCheckBox";
            this.foldCheckBox.Size = new System.Drawing.Size(366, 19);
            this.foldCheckBox.TabIndex = 12;
            this.foldCheckBox.Text = "Play keys that are too low or too high in the closest octave";
            this.foldCheckBox.UseVisualStyleBackColor = true;
            this.foldCheckBox.CheckedChanged += new System.EventHandler(this.Setting_Changed);
            //
            // startupCheckBox
            //
            this.startupCheckBox.AutoSize = true;
            this.startupCheckBox.Location = new System.Drawing.Point(15, 205);
            this.startupCheckBox.Name = "startupCheckBox";
            this.startupCheckBox.Size = new System.Drawing.Size(199, 19);
            this.startupCheckBox.TabIndex = 13;
            this.startupCheckBox.Text = "Open this window on startup";
            this.startupCheckBox.UseVisualStyleBackColor = true;
            this.startupCheckBox.CheckedChanged += new System.EventHandler(this.Setting_Changed);
            //
            // statusGroupBox
            //
            this.statusGroupBox.Controls.Add(this.deviceTitleLabel);
            this.statusGroupBox.Controls.Add(this.deviceStatusLabel);
            this.statusGroupBox.Controls.Add(this.gameTitleLabel);
            this.statusGroupBox.Controls.Add(this.gameStatusLabel);
            this.statusGroupBox.Controls.Add(this.consoleTitleLabel);
            this.statusGroupBox.Controls.Add(this.consoleStatusLabel);
            this.statusGroupBox.Controls.Add(this.lastKeyTitleLabel);
            this.statusGroupBox.Controls.Add(this.lastKeyLabel);
            this.statusGroupBox.Location = new System.Drawing.Point(12, 233);
            this.statusGroupBox.Name = "statusGroupBox";
            this.statusGroupBox.Size = new System.Drawing.Size(460, 114);
            this.statusGroupBox.TabIndex = 14;
            this.statusGroupBox.TabStop = false;
            this.statusGroupBox.Text = "Status";
            //
            // deviceTitleLabel
            //
            this.deviceTitleLabel.AutoSize = true;
            this.deviceTitleLabel.Location = new System.Drawing.Point(8, 21);
            this.deviceTitleLabel.Name = "deviceTitleLabel";
            this.deviceTitleLabel.Size = new System.Drawing.Size(45, 15);
            this.deviceTitleLabel.TabIndex = 0;
            this.deviceTitleLabel.Text = "Device:";
            //
            // deviceStatusLabel
            //
            this.deviceStatusLabel.AutoEllipsis = true;
            this.deviceStatusLabel.Location = new System.Drawing.Point(75, 21);
            this.deviceStatusLabel.Name = "deviceStatusLabel";
            this.deviceStatusLabel.Size = new System.Drawing.Size(379, 15);
            this.deviceStatusLabel.TabIndex = 1;
            this.deviceStatusLabel.Text = "Not connected";
            //
            // gameTitleLabel
            //
            this.gameTitleLabel.AutoSize = true;
            this.gameTitleLabel.Location = new System.Drawing.Point(8, 43);
            this.gameTitleLabel.Name = "gameTitleLabel";
            this.gameTitleLabel.Size = new System.Drawing.Size(41, 15);
            this.gameTitleLabel.TabIndex = 2;
            this.gameTitleLabel.Text = "Game:";
            //
            // gameStatusLabel
            //
            this.gameStatusLabel.AutoEllipsis = true;
            this.gameStatusLabel.Location = new System.Drawing.Point(75, 43);
            this.gameStatusLabel.Name = "gameStatusLabel";
            this.gameStatusLabel.Size = new System.Drawing.Size(379, 15);
            this.gameStatusLabel.TabIndex = 3;
            this.gameStatusLabel.Text = "Mordhau is not running";
            //
            // consoleTitleLabel
            //
            this.consoleTitleLabel.AutoSize = true;
            this.consoleTitleLabel.Location = new System.Drawing.Point(8, 65);
            this.consoleTitleLabel.Name = "consoleTitleLabel";
            this.consoleTitleLabel.Size = new System.Drawing.Size(53, 15);
            this.consoleTitleLabel.TabIndex = 4;
            this.consoleTitleLabel.Text = "Console:";
            //
            // consoleStatusLabel
            //
            this.consoleStatusLabel.AutoEllipsis = true;
            this.consoleStatusLabel.Location = new System.Drawing.Point(75, 65);
            this.consoleStatusLabel.Name = "consoleStatusLabel";
            this.consoleStatusLabel.Size = new System.Drawing.Size(379, 15);
            this.consoleStatusLabel.TabIndex = 5;
            this.consoleStatusLabel.Text = "-";
            //
            // lastKeyTitleLabel
            //
            this.lastKeyTitleLabel.AutoSize = true;
            this.lastKeyTitleLabel.Location = new System.Drawing.Point(8, 87);
            this.lastKeyTitleLabel.Name = "lastKeyTitleLabel";
            this.lastKeyTitleLabel.Size = new System.Drawing.Size(53, 15);
            this.lastKeyTitleLabel.TabIndex = 6;
            this.lastKeyTitleLabel.Text = "Last key:";
            //
            // lastKeyLabel
            //
            this.lastKeyLabel.AutoEllipsis = true;
            this.lastKeyLabel.Location = new System.Drawing.Point(75, 87);
            this.lastKeyLabel.Name = "lastKeyLabel";
            this.lastKeyLabel.Size = new System.Drawing.Size(379, 15);
            this.lastKeyLabel.TabIndex = 7;
            this.lastKeyLabel.Text = "-";
            //
            // testButton
            //
            this.testButton.Location = new System.Drawing.Point(12, 358);
            this.testButton.Name = "testButton";
            this.testButton.Size = new System.Drawing.Size(198, 29);
            this.testButton.TabIndex = 15;
            this.testButton.Text = "Play a test note in 3 seconds";
            this.toolTip.SetToolTip(this.testButton, "Gives you time to switch to the game.  Works without a MIDI device");
            this.testButton.UseVisualStyleBackColor = true;
            this.testButton.Click += new System.EventHandler(this.testButton_Click);
            //
            // connectButton
            //
            this.connectButton.Location = new System.Drawing.Point(342, 358);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(130, 29);
            this.connectButton.TabIndex = 16;
            this.connectButton.Text = "Connect";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            //
            // statusTimer
            //
            this.statusTimer.Interval = 1000;
            this.statusTimer.Tick += new System.EventHandler(this.statusTimer_Tick);
            //
            // LiveMidiForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 399);
            this.Controls.Add(this.deviceLabel);
            this.Controls.Add(this.deviceBox);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.instrumentLabel);
            this.Controls.Add(this.instrumentBox);
            this.Controls.Add(this.octaveLabel);
            this.Controls.Add(this.octaveNumeric);
            this.Controls.Add(this.delayLabel);
            this.Controls.Add(this.delayNumeric);
            this.Controls.Add(this.consoleKeyLabel);
            this.Controls.Add(this.consoleKeyBox);
            this.Controls.Add(this.setupKeyButton);
            this.Controls.Add(this.foldCheckBox);
            this.Controls.Add(this.startupCheckBox);
            this.Controls.Add(this.statusGroupBox);
            this.Controls.Add(this.testButton);
            this.Controls.Add(this.connectButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LiveMidiForm";
            this.Text = "Live MIDI Keyboard";
            this.Activated += new System.EventHandler(this.LiveMidiForm_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LiveMidiForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.LiveMidiForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.octaveNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.delayNumeric)).EndInit();
            this.statusGroupBox.ResumeLayout(false);
            this.statusGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label deviceLabel;
        private System.Windows.Forms.ComboBox deviceBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Label instrumentLabel;
        private System.Windows.Forms.ComboBox instrumentBox;
        private System.Windows.Forms.Label octaveLabel;
        private System.Windows.Forms.NumericUpDown octaveNumeric;
        private System.Windows.Forms.Label delayLabel;
        private System.Windows.Forms.NumericUpDown delayNumeric;
        private System.Windows.Forms.Label consoleKeyLabel;
        private System.Windows.Forms.ComboBox consoleKeyBox;
        private System.Windows.Forms.Button setupKeyButton;
        private System.Windows.Forms.CheckBox foldCheckBox;
        private System.Windows.Forms.CheckBox startupCheckBox;
        private System.Windows.Forms.GroupBox statusGroupBox;
        private System.Windows.Forms.Label deviceTitleLabel;
        private System.Windows.Forms.Label deviceStatusLabel;
        private System.Windows.Forms.Label gameTitleLabel;
        private System.Windows.Forms.Label gameStatusLabel;
        private System.Windows.Forms.Label consoleTitleLabel;
        private System.Windows.Forms.Label consoleStatusLabel;
        private System.Windows.Forms.Label lastKeyTitleLabel;
        private System.Windows.Forms.Label lastKeyLabel;
        private System.Windows.Forms.Button testButton;
        private System.Windows.Forms.Timer statusTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
