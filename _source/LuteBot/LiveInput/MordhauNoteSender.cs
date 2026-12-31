using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace LuteBot.LiveInput
{
    /// <summary>
    /// Plays single notes on the instrument the player is holding, by typing the game's instrument command into its console.
    /// The notes are sent one after another on a separate thread, so a chord is played as a very fast arpeggio
    /// </summary>
    public sealed class MordhauNoteSender : IDisposable
    {
        private const string NoteCommand = "EQUIPMENTCOMMAND";

        // If the player is faster than the game accepts notes, skip notes instead of playing them noticeably late
        private const int MaxNoteAgeMs = 250;

        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint period);

        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint period);

        private readonly record struct QueuedNote(int GameNote, long Time);

        private readonly BlockingCollection<QueuedNote> queue = new BlockingCollection<QueuedNote>();
        private readonly MordhauWindow window;
        private readonly Thread worker;

        // Plain values which are replaced by the UI and read by the worker
        private volatile Keys consoleKey = Keys.Home;
        private volatile int noteDelay = 18;

        /// <summary>
        /// The key that opens the console in the game
        /// </summary>
        public Keys ConsoleKey { get => consoleKey; set => consoleKey = value; }

        /// <summary>
        /// How long the game gets to receive the typed command before it is confirmed, in ms.  Notes can't follow each other faster than this
        /// </summary>
        public int NoteDelay { get => noteDelay; set => noteDelay = value; }

        public MordhauNoteSender(MordhauWindow window)
        {
            this.window = window;
            worker = new Thread(SendQueuedNotes) { IsBackground = true, Name = "Live MIDI", Priority = ThreadPriority.AboveNormal };
            worker.Start();
        }

        public void Send(int gameNote)
        {
            try
            {
                queue.Add(new QueuedNote(gameNote, Environment.TickCount64));
            }
            catch (InvalidOperationException) { } // Disposed while the MIDI thread was still delivering a note
        }

        private void SendQueuedNotes()
        {
            // By default Windows rounds sleeps up to about 16ms, which nearly doubles the time between the notes of a chord
            timeBeginPeriod(1);
            try
            {
                foreach (var note in queue.GetConsumingEnumerable())
                {
                    if (Environment.TickCount64 - note.Time > MaxNoteAgeMs)
                        continue;
                    var handle = window.GetHandle();
                    if (handle != IntPtr.Zero)
                        TypeNote(handle, note.GameNote);
                }
            }
            finally
            {
                timeEndPeriod(1);
            }
        }

        private void TypeNote(IntPtr handle, int gameNote)
        {
            if (!window.PostKeyDown(handle, ConsoleKey))
                return;

            // The console ignores text until another key is pressed, so that the key which opened it isn't typed into it.  ScrollLock does nothing else
            window.PostKeyDown(handle, Keys.Scroll);

            // Never press the keys of these letters: if the console didn't open, they would control the player's character
            foreach (char character in $"{NoteCommand} {gameNote}")
                window.PostCharacter(handle, character);

            // Gives the game time to receive the text, and keeps the notes apart
            Thread.Sleep(NoteDelay);
            // The console reacts to releasing Enter, not to pressing it
            window.PostKeyUp(handle, Keys.Enter);
        }

        public void Dispose()
        {
            if (queue.IsAddingCompleted)
                return;
            queue.CompleteAdding();
            // Whatever is still queued is either sent or too old within this time
            if (worker.Join(MaxNoteAgeMs * 2))
                queue.Dispose();
        }
    }
}
