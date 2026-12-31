namespace LuteBot.LiveInput
{
    /// <summary>
    /// What has to happen to a key of the MIDI device before the game can play it.
    /// Immutable, because it is read on the MIDI thread while the UI replaces it.
    /// </summary>
    public sealed record LiveNoteSettings
    {
        // Same meaning as in UI.Utils.Instrument
        public int LowestPlayedNote { get; init; }
        public int LowestSentNote { get; init; }
        public int NoteCount { get; init; }

        public int OctaveShift { get; init; }
        public bool FoldOutOfRange { get; init; } = true;
    }

    public static class LiveNoteMapper
    {
        private static readonly string[] noteNames = { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B" };

        /// <summary>
        /// Converts a MIDI note to the note id that the game's instrument command expects
        /// </summary>
        /// <returns>The note id, or null if the instrument can't play the note</returns>
        public static int? ToGameNote(int midiNote, LiveNoteSettings settings)
        {
            int lowest = settings.LowestPlayedNote;
            int highest = lowest + settings.NoteCount - 1;
            int note = midiNote + settings.OctaveShift * 12;

            if (settings.FoldOutOfRange)
            {
                // Only move by whole octaves, so it stays the same note
                if (note < lowest)
                    note += (lowest - note + 11) / 12 * 12;
                else if (note > highest)
                    note -= (note - highest + 11) / 12 * 12;
            }

            if (note < lowest || note > highest)
                return null;
            return note - lowest + settings.LowestSentNote;
        }

        /// <summary>
        /// The name of a MIDI note, where 60 is C4
        /// </summary>
        public static string GetNoteName(int midiNote)
        {
            return noteNames[midiNote % 12] + (midiNote / 12 - 1);
        }
    }
}
