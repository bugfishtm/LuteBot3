# Tutorials  

If you're looking for guidance on using this software, you're in the right place! Below, you'll find helpful resources, including videos and documentation, to assist both end-users and developers in understanding and working with the project.  

--- 

## Live MIDI Keyboard

Connect a MIDI keyboard and play the lute or flute in Mordhau yourself. LuteMod is not needed for this.

![Image](./screenshots/live_midi.png)

1. Plug in the device and open Window -> Live MIDI Keyboard.
2. Once only: Close Mordhau and click `Set up this key in Mordhau...`. LuteBot plays the notes through the console of the game, so it needs a key which opens it.
3. Start Mordhau and press that key to check it, a console has to open. If it does not, choose the same key as console key in Mordhau's own settings.
4. Choose your device and the instrument you are holding in the game, and click Connect.
5. Switch to the game, take out the instrument, and play.

`Play a test note in 3 seconds` checks the connection to the game without a MIDI device.

- **Octave shift:** Moves everything you play up or down, for small keyboards.
- **Note cooldown:** The game gets one note after another, so a chord is a very fast arpeggio. Lower is tighter, but raise it if notes go missing.
- **Note length:** Notes ring out by themselves, releasing a key does not stop them. Pedals, pitch bend, velocity and drum pads (channel 10) are ignored.
- **Chat:** Do not type in the chat of the game while playing, the notes would be typed into it.

---

## LuteMod Controls

These controls follow your own key settings in Mordhau, so you can change them there:

| Control | Action |
|---|---|
| Kick | Open the menu, or go to the next page while it is open |
| Arrow Left / Right | Change the menu page |
| Ctrl + Arrow Left / Right | Change the menu page, 5 pages at a time |
| Equipment Select 0-9 | Select a song or a mirror target from the menu |
| Feint (not Parry/Feint) | Play or pause |

These controls are fixed. What you change with them stays when you die, and is reset in a new game:

| Control | Action |
|---|---|
| Numpad 1 | Toggle the voice. Use it sparingly, moderators may ban you if it makes it hard to hear the combat |
| Arrow Up / Down | Pitch up or down, for the instrument you are holding |
| Arrow Left / Right | Flute cutting, -1 or +1 octave. The flute ignores that many of the lowest octaves when it copies from the lute |
| Ctrl + Arrow Up | Toggle duplication. All notes of the instrument you are holding are also played by your other instruments |
| Ctrl + Arrow Down | Toggle copying. The type of instrument you are holding also plays the notes of the other types |

---

## Mirroring

Mirroring plays the same song as another bard. Open the LuteMod menu with Kick, the bards you can mirror are at the beginning of the list. Avoid it if your ping, or the ping of the other bard, is higher than 100. You do not hear the delay yourself, but everybody else on the server does.

---

## Video Tutorials  
If this repository contains a `_videos` folder, be sure to check there for recordings.  

---

## Developer Resources  

For users looking to extend, customize, or integrate this software, the following resources provide essential documentation:  

[Documentation](https://bugfishtm.github.io/LuteBot3/){.md-button}
