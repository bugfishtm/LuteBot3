# LuteBot 3

LuteBot 3: Play Music in Mordhau, from MIDI Files or Live with Your Own Keyboard.


!!! danger "LuteBot is a community tool and is not affiliated with the developers of Mordhau. It installs a mod and plays music in the game for you. Use it at your own risk, and respect the rules of the server you are playing on."


-----------

## Introduction

LuteBot 3 is a music tool for Mordhau on Windows. It turns MIDI files into songs which your character plays on the lute and the flute, and it lets you connect a real MIDI keyboard to play these instruments live in the game. Whether you want to perform a prepared concert or improvise on the battlefield, LuteBot brings your music into Mordhau.

![Image](./screenshots/software.png)

-----------

## Features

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

![Image](./screenshots/track_selection.png)

![Image](./screenshots/guild_library.png)

## Security Notes

- **Console Key:** The setup of the Live MIDI Keyboard adds one console key to Mordhau's `Input.ini`. The original file is kept next to it as `Input.ini.lutebot-backup`.
- **Mods:** The LuteMod installer copies LuteMod and the mod loader into your Mordhau folder.
- **Updates:** The built-in update function installs the [releases of this repository](https://github.com/bugfishtm/LuteBot3/releases), after asking you.

-----------

## Screenshots  
Check out our [Screenshots Gallery](./screenshots.html) for a visual overview of the project. You’ll find images showcasing key features and user interface design, offering a preview of what to expect.

-----------

## Tutorials  
Visit the [Tutorials Page](./tutorials.html) for a collection of step-by-step guides that will help you get the most out of the project. These tutorials cover everything from installation to advanced functionality.

-----------

## Downloads  
The [Downloads Section](./download.html) provides all the necessary files to get started with the project, including the latest software versions and any related resources.

-----------

## Installation  
Follow the clear and detailed instructions in our [Installation Guide](./installation.html) to set up the project. This guide will help you get everything running smoothly on your system.

-----------

## Contributing  
Find out how you can contribute to the project by visiting the [Contributing Page](./contributing.html). Whether you want to report bugs, suggest features, or submit improvements, we welcome your involvement.

-----------

## Warranty  
Review the terms of our warranty on the [Warranty Information Page](./warranty.html). This page outlines the scope of support and any applicable guarantees.

-----------

## Support  
If you need assistance, visit the [Support Page](./support.html) to find the available channels for getting help with any issues or questions you might have.

-----------

## License  
Get the full details on licensing by checking out the [License Information Page](./license.html). This section includes the terms and conditions under which the project is distributed.

-----------

## Credits  
This project is based on the work of others:

- **Monty** created [LuteBot 2](https://github.com/MontyLeGueux/Lutebot-2) and [LuteMod](https://mordhau.mod.io/lutemod), and allowed LuteMod to be packaged with LuteBot.
- **Dimencia** created [LuteBot 3](https://github.com/Dimencia/LuteBot3), which this repository is based on, and continued LuteMod. If you want to show your appreciation, you can [donate to Dimencia](https://www.paypal.com/donate/?hosted_button_id=3PSW26CRK3CKQ).
- **cswic** created the [mod loader](https://mordhau.mod.io/clientside-mod-autoloader), and allowed it to be packaged with LuteBot.
- **Bardlord** hosts the Guild Library of the [Bard's Guild](https://discord.gg/4xnJVuz).
