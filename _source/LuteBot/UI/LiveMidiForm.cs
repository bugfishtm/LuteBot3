using LuteBot.Config;
using LuteBot.LiveInput;
using LuteBot.UI.Utils;

namespace LuteBot.UI
{
    /// <summary>
    /// Connects a MIDI keyboard (or any other MIDI device) and plays it live in the game
    /// </summary>
    public partial class LiveMidiForm : Form
    {
        private const int WM_DEVICECHANGE = 0x0219;
        private const int TestNote = 60;
        private const int TestNoteDelayMs = 3000;

        private readonly MordhauWindow gameWindow = new MordhauWindow();
        private readonly MordhauNoteSender sender;
        private readonly LiveMidiPlayer player;

        private bool loadingSettings;
        private bool devicesChanged;

        public LiveMidiForm()
        {
            InitializeComponent();

            sender = new MordhauNoteSender(gameWindow);
            player = new LiveMidiPlayer(sender);
            player.KeyPressed += Player_KeyPressed;

            instrumentBox.DisplayMember = "Name";
            foreach (var instrument in Instrument.Prefabs.Values)
                instrumentBox.Items.Add(instrument);
            consoleKeyBox.Items.AddRange(MordhauConsoleKey.SupportedKeys);

            LoadSettings();
            RefreshDevices(ConfigManager.GetProperty(PropertyItem.LastMidiDeviceUsed));
            UpdateStatus();
            statusTimer.Start();
        }

        private void LoadSettings()
        {
            loadingSettings = true;
            try
            {
                int instrumentId = ConfigManager.GetIntegerProperty(PropertyItem.LiveMidiInstrument);
                var instruments = instrumentBox.Items.Cast<Instrument>().ToList();
                if (instruments.Count > 0)
                    instrumentBox.SelectedIndex = Math.Max(0, instruments.FindIndex(i => i.Id == instrumentId));

                octaveNumeric.Value = Math.Clamp(ConfigManager.GetIntegerProperty(PropertyItem.LiveMidiOctaveShift), octaveNumeric.Minimum, octaveNumeric.Maximum);
                delayNumeric.Value = Math.Clamp(ConfigManager.GetIntegerProperty(PropertyItem.NoteCooldown), delayNumeric.Minimum, delayNumeric.Maximum);
                foldCheckBox.Checked = ConfigManager.GetBooleanProperty(PropertyItem.LiveMidiFoldNotes);
                startupCheckBox.Checked = ConfigManager.GetBooleanProperty(PropertyItem.LiveMidi);

                // Compare the values instead of the names, because PageDown is also called Next
                var consoleKey = ConfigManager.GetKeybindProperty(PropertyItem.OpenConsole);
                if (consoleKey == Keys.End) // The suicide key in Mordhau
                    consoleKey = Keys.Home;
                var keyName = MordhauConsoleKey.SupportedKeys.FirstOrDefault(k => Enum.Parse<Keys>(k) == consoleKey) ?? consoleKey.ToString();
                if (!consoleKeyBox.Items.Contains(keyName))
                    consoleKeyBox.Items.Add(keyName);
                consoleKeyBox.SelectedItem = keyName;
            }
            finally
            {
                loadingSettings = false;
            }
            ApplySettings();
        }

        private void ApplySettings()
        {
            if (instrumentBox.SelectedItem is Instrument instrument)
            {
                player.Settings = new LiveNoteSettings
                {
                    LowestPlayedNote = instrument.LowestPlayedNote,
                    LowestSentNote = instrument.LowestSentNote,
                    NoteCount = instrument.NoteCount,
                    OctaveShift = (int)octaveNumeric.Value,
                    FoldOutOfRange = foldCheckBox.Checked
                };
            }
            sender.NoteDelay = (int)delayNumeric.Value;
            sender.ConsoleKey = Enum.Parse<Keys>((string)consoleKeyBox.SelectedItem);
            setupKeyButton.Enabled = MordhauConsoleKey.SupportedKeys.Contains(consoleKeyBox.SelectedItem);
            UpdateConsoleStatus();
        }

        private static string GetInputIniPath()
        {
            var iniPath = ConfigManager.GetProperty(PropertyItem.MordhauInputIniLocation);
            if (string.IsNullOrWhiteSpace(iniPath) || !File.Exists(iniPath))
                iniPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mordhau", "Saved", "Config", "WindowsClient", "Input.ini");
            return iniPath;
        }

        private void UpdateConsoleStatus()
        {
            var keyName = (string)consoleKeyBox.SelectedItem;
            bool isSetUp = false;
            try
            {
                var iniPath = GetInputIniPath();
                isSetUp = File.Exists(iniPath) && MordhauConsoleKey.IsSetUp(File.ReadAllText(iniPath), keyName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { }
            consoleStatusLabel.Text = isSetUp ? $"{keyName} is set up in Mordhau" : $"{keyName} is not set up yet, use the button above";
            consoleStatusLabel.ForeColor = isSetUp ? SystemColors.ControlText : Color.Firebrick;
        }

        private void Setting_Changed(object source, EventArgs e)
        {
            if (loadingSettings)
                return;
            ApplySettings();

            if (instrumentBox.SelectedItem is Instrument instrument)
                ConfigManager.SetProperty(PropertyItem.LiveMidiInstrument, instrument.Id.ToString());
            ConfigManager.SetProperty(PropertyItem.LiveMidiOctaveShift, ((int)octaveNumeric.Value).ToString());
            ConfigManager.SetProperty(PropertyItem.LiveMidiFoldNotes, foldCheckBox.Checked.ToString());
            ConfigManager.SetProperty(PropertyItem.NoteCooldown, ((int)delayNumeric.Value).ToString());
            ConfigManager.SetProperty(PropertyItem.OpenConsole, (string)consoleKeyBox.SelectedItem);
            ConfigManager.SetProperty(PropertyItem.LiveMidi, startupCheckBox.Checked.ToString());
            ConfigManager.SaveConfig();
        }

        private void RefreshDevices(string selectName)
        {
            List<string> names;
            string notConnectedText;
            try
            {
                names = LiveMidiPlayer.GetDeviceNames();
                notConnectedText = names.Count > 0 ? "Not connected" : "No MIDI device found, plug one in";
            }
            catch (Exception ex)
            {
                names = new List<string>();
                notConnectedText = "Could not read the MIDI devices: " + ex.Message;
            }

            // Two identical devices only differ in their position, so keep that if the names didn't change
            if (!names.SequenceEqual(deviceBox.Items.Cast<string>()))
            {
                deviceBox.Items.Clear();
                deviceBox.Items.AddRange(names.ToArray());
            }
            if (deviceBox.SelectedIndex < 0 && names.Count > 0)
                deviceBox.SelectedIndex = Math.Max(0, names.IndexOf(selectName));

            if (player.IsConnected && !names.Contains(player.DeviceName))
            {
                var name = player.DeviceName;
                player.Disconnect();
                deviceStatusLabel.Text = $"{name} was unplugged";
            }
            else if (!player.IsConnected)
            {
                deviceStatusLabel.Text = notConnectedText;
            }
            UpdateConnectButton();
        }

        private void UpdateConnectButton()
        {
            connectButton.Text = player.IsConnected ? "Disconnect" : "Connect";
            connectButton.Enabled = player.IsConnected || deviceBox.SelectedIndex >= 0;
            deviceBox.Enabled = !player.IsConnected;
        }

        private void connectButton_Click(object source, EventArgs e)
        {
            if (player.IsConnected)
            {
                player.Disconnect();
                deviceStatusLabel.Text = "Not connected";
            }
            else
            {
                var name = (string)deviceBox.SelectedItem;
                try
                {
                    player.Connect(deviceBox.SelectedIndex, name);
                    deviceStatusLabel.Text = "Connected to " + name;
                    ConfigManager.SetProperty(PropertyItem.LastMidiDeviceUsed, name);
                    ConfigManager.SaveConfig();
                }
                catch (Exception ex)
                {
                    deviceStatusLabel.Text = "Not connected";
                    MessageBox.Show(this, $"Could not connect to {name}\n\nMost MIDI devices can only be used by one program at a time, so close other music programs and try again\n\n{ex.Message}", "Live MIDI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            UpdateConnectButton();
        }

        private void refreshButton_Click(object source, EventArgs e)
        {
            RefreshDevices(deviceBox.SelectedItem as string);
        }

        private void Player_KeyPressed(int midiNote, int? gameNote)
        {
            var name = LiveNoteMapper.GetNoteName(midiNote);
            var text = gameNote != null ? $"{name} (plays note {gameNote} in the game)" : $"{name} (the instrument can't play it)";
            try
            {
                BeginInvoke(() => lastKeyLabel.Text = text);
            }
            catch (InvalidOperationException) { } // The window is closing
        }

        private async void testButton_Click(object source, EventArgs e)
        {
            testButton.Enabled = false;
            await Task.Delay(TestNoteDelayMs);
            if (IsDisposed)
                return;
            var gameNote = LiveNoteMapper.ToGameNote(TestNote, player.Settings);
            if (gameNote != null)
                sender.Send(gameNote.Value);
            Player_KeyPressed(TestNote, gameNote);
            testButton.Enabled = true;
        }

        private void setupKeyButton_Click(object source, EventArgs e)
        {
            var keyName = (string)consoleKeyBox.SelectedItem;
            var iniPath = GetInputIniPath();

            if (!File.Exists(iniPath))
            {
                MessageBox.Show(this, $"Could not find the Mordhau settings at {iniPath}\n\nStart Mordhau once, so that it creates them", "Live MIDI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MordhauWindow.IsGameRunning())
            {
                MessageBox.Show(this, "Close Mordhau first, it would overwrite the change", "Live MIDI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this, $"This lets {keyName} open the console in Mordhau, which LuteBot needs to play notes\n\nThe key is added to {iniPath}\nKeys that already open the console keep working, and a backup is saved next to the file", "Live MIDI", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK)
                return;

            try
            {
                bool added = MordhauConsoleKey.AddToFile(iniPath, keyName);
                UpdateConsoleStatus();
                MessageBox.Show(this, added ? $"{keyName} now opens the console in Mordhau" : $"{keyName} was already set up", "Live MIDI", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Could not change {iniPath}\n\nLuteBot may need to run as Administrator\n\n{ex.Message}", "Live MIDI", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void statusTimer_Tick(object source, EventArgs e)
        {
            if (devicesChanged)
            {
                devicesChanged = false;
                RefreshDevices(deviceBox.SelectedItem as string);
            }
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (gameWindow.GetHandle() == IntPtr.Zero)
                gameStatusLabel.Text = "Mordhau is not running";
            else if (gameWindow.IsAccessDenied)
                gameStatusLabel.Text = "Mordhau runs as administrator, start LuteBot as administrator too";
            else
                gameStatusLabel.Text = "Mordhau is running";
        }

        private void LiveMidiForm_Activated(object source, EventArgs e)
        {
            // Some of these can also be changed in the settings window
            LoadSettings();
        }

        protected override void WndProc(ref Message m)
        {
            // Windows sends several of these when a device is plugged in or out, so let the timer handle them at once
            if (m.Msg == WM_DEVICECHANGE)
                devicesChanged = true;
            base.WndProc(ref m);
        }

        private void LiveMidiForm_FormClosing(object source, FormClosingEventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowPositionUtils.UpdateBounds(PropertyItem.LiveMidiPos, Location);
            ConfigManager.SaveConfig();
        }

        private void LiveMidiForm_FormClosed(object source, FormClosedEventArgs e)
        {
            statusTimer.Stop();
            player.Dispose();
            sender.Dispose();
        }
    }
}
