# Amands Graphics - Re

An updated iteration of **Amands Graphics** for SPT 4.1.x, with support for specific modded maps and a number of fixes to the original.

![Ice-Breaker](images/showcaseice1.png)
![Terminal](images/showcaseterm1.png)

## Supported maps

All the maps from the original mod, plus:

| Map | Notes |
| --- | --- |
| [ManimalIcebreaker](https://github.com/danauraborealis/ManimalIcebreaker) | Tone mapper presets, Override Ambient, Mystical Glow |
| [ManimalTerminal](https://github.com/danauraborealis/ManimalTerminal) | Tone mapper presets, Override Ambient, Mystical Glow |
| Labyrinth | Tone mapper presets, Mystical Glow |

The map-specific code only runs on these maps. Without the map mods installed, the mod behaves like the original.

## Features

- **Override Ambient** (Icebreaker and Terminal). Mystical Glow and Night AmbientLight add light on top of the map's own ambient instead of replacing it, and the map's original ambient is restored when they are switched off.
- **More robust updates.** An error in one effect no longer stops the others. The first failure of each is logged.
- **Late lookups.** The weather controller, sky and level settings are looked up again if they don't exist yet when the camera first enables, which is the case on custom maps.
- **Removed fog tampering.** Removed anything related to fog, this allows the use of something like [FogSix](https://github.com/matsixx/FogSix).

## Installation

1. Download the latest release.
2. Delete any existing Amands Graphics DLL from `BepInEx/plugins`. Two copies will conflict.
3. Copy the new DLL into `BepInEx/plugins`.
4. Start the game once. The config file is created in `BepInEx/config`.

## Configuration

Settings are in `BepInEx/config` and can be edited in-game with the BepInEx Configuration Manager. Each supported map has its own section. Advanced settings are hidden until you turn on advanced settings in the manager.

By default the graphics can be toggled in a raid with the configured toggle key (Insert).

## Known limitations/Issues

- **Sun Color** may do nothing if another mod rebuilds the sun gradient, for example a weather or sky mod. When this happens, AmandsGraphics logs a line and leaves the gradient alone.
- **Sun Mesh Brightness and Sky Brightness** have no visible effect on Icebreaker while its `StaticSkybox` option is on.
- **Terminal and Icebreaker** are set at night, so sun-based settings are hard to see.
- Some Amands effects, such as Flashlight and Bloom Intensity, depend on the camera components the map provides, and may do nothing on custom maps.
- **SurroundDOF** and **OpticDOF** Zoom setting does nothing.
  
## Reporting issues

Please attach `BepInEx/LogOutput.log` and say which map you were on. Lines starting with `[AmandsGraphics]` are the most useful.

## Credits

- **Original project:** Amands Graphics
- **Original authors:** Amands2Mello and ArchangelWTF. All original work remains theirs.
- Map support by the maintainers of ManimalIcebreaker and ManimalTerminal is not part of this mod; it only adds compatibility with them.

## Virus total results.

 [Results](https://www.virustotal.com/gui/file/78d0ec8d798f1836fd8c75bacd25bbb599134a54da34f300bc18ff3c621475ae?nocache=1)

## Licence

The original project is MIT licensed, and this fork keeps that licence. See `LICENSE`.

## Disclaimer

This project is an unofficial modification of the original Amands Graphics. It is not affiliated with or endorsed by the original developers.

[hazardnewt](https://hazardnewt.github.io)
