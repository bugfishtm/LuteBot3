using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Multimedia;

namespace LuteBot.LiveInput
{
    /// <summary>
    /// Listens to a MIDI device, like a keyboard, and plays its keys in the game while they are pressed
    /// </summary>
    public sealed class LiveMidiPlayer : IDisposable
    {
        private const int DrumChannel = 9;

        private readonly MordhauNoteSender sender;
        private volatile LiveNoteSettings settings = new LiveNoteSettings();
        private IInputDevice device;

        /// <summary>
        /// The name of the connected device, or null
        /// </summary>
        public string DeviceName { get; private set; }

        public bool IsConnected => device != null;

        public LiveNoteSettings Settings { get => settings; set => settings = value; }

        /// <summary>
        /// A key was pressed: the MIDI note, and the note id sent to the game or null if the instrument can't play it.
        /// Raised on the MIDI thread
        /// </summary>
        public event Action<int, int?> KeyPressed;

        public LiveMidiPlayer(MordhauNoteSender sender)
        {
            this.sender = sender;
        }

        public static List<string> GetDeviceNames()
        {
            var names = new List<string>();
            foreach (var inputDevice in InputDevice.GetAll())
            {
                using (inputDevice)
                    names.Add(inputDevice.Name);
            }
            return names;
        }

        /// <summary>
        /// Connects to a device from GetDeviceNames.  Needs both index and name, because two identical devices have the same name
        /// </summary>
        public void Connect(int index, string name)
        {
            Disconnect();
            if (index < 0 || index >= InputDevice.GetDevicesCount())
                throw new InvalidOperationException($"{name} is not connected anymore");
            var inputDevice = InputDevice.GetByIndex(index);
            if (inputDevice.Name != name)
            {
                inputDevice.Dispose();
                throw new InvalidOperationException($"{name} is not connected anymore");
            }
            Connect(inputDevice, name);
        }

        public void Connect(IInputDevice inputDevice, string name)
        {
            Disconnect();
            inputDevice.EventReceived += Device_EventReceived;
            try
            {
                inputDevice.StartEventsListening();
            }
            catch
            {
                inputDevice.EventReceived -= Device_EventReceived;
                inputDevice.Dispose();
                throw;
            }
            device = inputDevice;
            DeviceName = name;
        }

        public void Disconnect()
        {
            var oldDevice = device;
            if (oldDevice == null)
                return;
            device = null;
            DeviceName = null;
            oldDevice.EventReceived -= Device_EventReceived;
            try
            {
                oldDevice.StopEventsListening();
            }
            catch (Exception ex) when (ex is MidiDeviceException || ex is InvalidOperationException) { } // It was unplugged, so there is nothing to stop
            oldDevice.Dispose();
        }

        private void Device_EventReceived(object source, MidiEventReceivedEventArgs e)
        {
            // Many keyboards send velocity 0 instead of a NoteOff.  The game has no command to end a note, so releasing a key does nothing
            if (e.Event is not NoteOnEvent noteOn || noteOn.Velocity == 0 || noteOn.Channel == DrumChannel)
                return;

            int midiNote = noteOn.NoteNumber;
            var gameNote = LiveNoteMapper.ToGameNote(midiNote, settings);
            if (gameNote != null)
                sender.Send(gameNote.Value);
            KeyPressed?.Invoke(midiNote, gameNote);
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
