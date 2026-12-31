# LuteBot 3 


> ⚠️ LuteBot is a community tool and is not affiliated with the developers of Mordhau. It installs a mod and plays music in the game for you. Use it at your own risk, and respect the rules of the server you are playing on.

## 🔍 Introduction

> [!TIP]
> Users are welcome to create issues or feature requests, which will be reviewed and responded to within 1–3 weeks.

LuteBot 3 is a music tool for Mordhau on Windows. It turns MIDI files into songs which your character plays on the lute and the flute, and it lets you connect a real MIDI keyboard to play these instruments live in the game. Whether you want to perform a prepared concert or improvise on the battlefield, LuteBot brings your music into Mordhau.

![Image](./_screenshots/software.png)

## ✨ Features

This tool converts MIDI files into partitions for the included mod LuteMod, which plays them in the game on all of your equipped instruments at once. You decide which tracks and channels are played by the lute and which by the flute, align them visually to the range of the instrument, and add or remove single notes in the piano roll. LuteMod prefers the instrument you are holding, and uses another one of the same type when it is busy. All settings are stored inside the MIDI file itself, so you can send a finished song to somebody else and it still works in any other MIDI player.

The Live MIDI Keyboard connects a MIDI keyboard, or any other MIDI device, and plays every key you press on the lute or flute in Mordhau. LuteMod is not needed for this. The built-in Guild Library lets you search the song collection of the [Bard's Guild](https://discord.gg/4xnJVuz) and downloads the songs you select. The game Rust, which older versions supported, is no longer supported.

| Name | Description |
|---|---|
| Live MIDI Keyboard | Play the lute or flute in the game yourself, with a MIDI keyboard or any other MIDI device. |
| LuteMod Installer | Installs LuteMod and the mod loader into Mordhau. |
| LuteMod Partitions | Saves MIDI files as songs for LuteMod. Partitions can be edited, imported and exported. |
| Track Selection | Choose the tracks and channels for each instrument, and align them visually to its range. |
| Piano Roll | View, add and remove individual notes. |
| Guild Library | Search, filter and download songs from the Bard's Guild MIDI library. |
| MIDI Embed | Stores the song settings inside the MIDI file, so it can be shared with its settings intact. |
| Drum Removal | Removes the drums from songs for Mordhau automatically. |
| Transposition | LuteMod moves notes which are out of range for the instrument. |
| Mirroring | LuteMod can play the same song as another bard, at the same time. |

![Image](./_screenshots/track_selection.png)

![Image](./_screenshots/guild_library.png)

## 🖱️ Usage Information

- Install the [.NET 7 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/7.0), if it is not on your computer yet.
- Extract the preferred version from _releases/_executable/VERSION.zip to a folder on your computer.
- Ensure all files in the folder remain together.
- Run LuteBot.exe.
- If you are asked to install LuteMod, click yes. You can also do this later at LuteMod -> Install LuteMod.
- Open the game and check that the menu of the mod loader shows LuteMod as loaded.
- Take out an instrument in the game and press Kick to open the list of songs. Select a song with the number keys, and press Feint to play or pause it.

### 🎹 Live MIDI Keyboard

Connect a MIDI keyboard and play the lute or flute in Mordhau yourself. LuteMod is not needed for this.

![Image](./_screenshots/live_midi.png)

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

### 🎮 LuteMod Controls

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

### 🪞 Mirroring

Mirroring plays the same song as another bard. Open the LuteMod menu with Kick, the bards you can mirror are at the beginning of the list. Avoid it if your ping, or the ping of the other bard, is higher than 100. You do not hear the delay yourself, but everybody else on the server does.

## 🛡️ Security Notes

- **Console Key:** The setup of the Live MIDI Keyboard adds one console key to Mordhau's `Input.ini`. The original file is kept next to it as `Input.ini.lutebot-backup`.
- **Mods:** The LuteMod installer copies LuteMod and the mod loader into your Mordhau folder.
- **Updates:** The built-in update function installs the [releases of this repository](https://github.com/bugfishtm/LuteBot3/releases), after asking you.

## ❓ Support Channels

If you encounter any issues or have questions while using this software, feel free to contact us:

- **GitHub Issues** is the main platform for reporting bugs, asking questions, or submitting feature requests: [https://github.com/bugfishtm/LuteBot3/issues](https://github.com/bugfishtm/LuteBot3/issues)
- **Discord Community** is available for live discussions, support, and connecting with other users: [Join us on Discord](https://discord.com/invite/xCj7AEMmye)  
- **Bard's Guild** is the Discord community for bards in Mordhau, and for help with LuteMod and songs: [Join the Bard's Guild](https://discord.gg/4xnJVuz)  
- **Email support** is recommended only for urgent security-related issues: [security@bugfish.eu](mailto:security@bugfish.eu)


## 📢 Spread the Word

Help us grow by sharing this project with others! You can:  

* **Tweet about it** – Share your thoughts on [Twitter/X](https://twitter.com) and link us!  
* **Post on LinkedIn** – Let your professional network know about this project on [LinkedIn](https://www.linkedin.com).  
* **Share on Reddit** – Talk about it in relevant subreddits like [r/Mordhau](https://www.reddit.com/r/Mordhau/) or [r/opensource](https://www.reddit.com/r/opensource/).  
* **Tell Your Community** – Spread the word in Discord servers, Slack groups, and forums.  

## 📁 Repository Structure 

This table provides an overview of key files and folders related to the repository. Click on the links to access each file for more detailed information. If certain folders are missing from the repository, they are irrelevant to this project.

|Document Type|Description|
|----|-----|
| [.github](.github) | Folder with github setup files. |
| [_changelogs](_changelogs) | Folder for changelogs. |
| [_images](_images) | Folder for project images. |
| [_licenses](_licenses) | Folder with the licenses of third-party libraries. |
| [_releases](_releases) | Folder for releases. |
| [_screenshots](_screenshots) | Folder with project screenshots. |
| [_source](_source) | Folder with the source code. Open `LuteBot.sln` in Visual Studio. |
| [_videos](_videos) | Folder with videos related to the project. |
| [docs](docs) | Folder for Github Pages Documentation. |
| [.gitattributes](.gitattributes) | Repository setting file. Only for development purposes. |
| [.gitignore](.gitignore) | Repository ignore file. Only for development purposes. |
| [CHANGELOG.md](CHANGELOG.md) | Information about the changelogs of this project. |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Information about contributions to this project. |
| [LICENSE.md](LICENSE.md) | License of this project. |
| [README.md](README.md) | Readme of this project. You are currently looking at this file. |
| [SECURITY.md](SECURITY.md) | Information about reporting security issues. |
| [github_reset.bat](github_reset.bat) | File to reset this repository. Only for development purposes. |
| [github_update.bat](github_update.bat) | File to update this repository. Only for development purposes. |

## 📑 Changelog Information

Refer to the `_changelogs` folder for detailed insights into the changes made across different versions. The changelogs are available in **HTML format** within this folder, providing a structured record of updates, modifications, and improvements over time. Additionally, **GitHub Releases** follow the same structure and also include these changelogs for easy reference.

## 🤝 Community Guidelines

We’re on a mission to create groundbreaking solutions, pushing the boundaries of technology. By being here, you’re an integral part of that journey. 

**Positive Guidelines:**
- Be kind, empathetic, and respectful in all interactions.
- Engage thoughtfully, offering constructive, solution-oriented feedback.
- Foster an environment of collaboration, support, and mutual respect.

**Unacceptable Behavior:**
- Harassment, hate speech, or offensive language.
- Personal attacks, discrimination, or any form of bullying.
- Sharing private or sensitive information without explicit consent.

Let’s collaborate, inspire one another, and build something extraordinary together!

## 🛡️ Warranty and Security

I take security seriously and appreciate responsible disclosure. If you discover a vulnerability, please follow these steps:

- **Do not** report it via public GitHub issues or discussions. Instead, please contact the [security@bugfish.eu](mailto:security@bugfish.eu) email address directly.   
- Provide as much detail as possible, including a description of the issue, steps to reproduce it, and its potential impact.  

I aim to acknowledge reports within **2–4 weeks** and will update you on our progress once the issue is verified and addressed.

This software is provided as-is, without any guarantees of security, reliability, or fitness for any particular purpose. We do not take responsibility for any damage, data loss, security breaches, or other issues that may arise from using this software. By using this software, you agree that We are not liable for any direct, indirect, incidental, or consequential damages. Use it at your own risk.

## 🙏 Credits

This project is based on the work of others:

- **Monty** created [LuteBot 2](https://github.com/MontyLeGueux/Lutebot-2) and [LuteMod](https://mordhau.mod.io/lutemod), and allowed LuteMod to be packaged with LuteBot.
- **Dimencia** created [LuteBot 3](https://github.com/Dimencia/LuteBot3), which this repository is based on, and continued LuteMod. If you want to show your appreciation, you can [donate to Dimencia](https://www.paypal.com/donate/?hosted_button_id=3PSW26CRK3CKQ).
- **cswic** created the [mod loader](https://mordhau.mod.io/clientside-mod-autoloader), and allowed it to be packaged with LuteBot.
- **Bardlord** hosts the Guild Library of the [Bard's Guild](https://discord.gg/4xnJVuz).

## 📜 License Information

The license for this software can be found in the [LICENSE.md](LICENSE.md) file. Third-party licenses are located in the ./_licenses folder. The software may also include additional licensed software or libraries.

🐟 Bugfish
