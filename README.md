# SoundLimit

A small client side BepInEx 5 plugin for Nuclear Option that lets more sounds play at once.

SoundLimit is also built into [PTA Optimisation and Fixes Pack](https://github.com/Tomosnuclearbombos/pta-optimisation-and-fixes-pack).

The game uses Unity's default limit of 64 sounds playing at the same time (512 tracked). In big fights every engine, gun, missile, flare and explosion competes for those 64, so the quieter sounds drop out. SoundLimit raises the limit to Unity's maximum of 255 (1024 tracked) at the main menu, and again if your sound device changes (such as plugging in a headset). It is for Nuclear Option 0.35.

It changes no game files and only touches your own audio. It has no effect on other players or on servers.

## Install with NOMM (easiest)

SoundLimit is listed in [NOMM, the Nuclear Option Mod Manager](https://github.com/Combat787/NuclearOptionModManager/releases/latest). Install NOMM, search for SoundLimit and press install. NOMM sets up BepInEx for you and keeps SoundLimit updated.

## Install by hand

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) in your Nuclear Option folder and start the game once.
2. Download `SoundLimit.dll` from the [latest release](https://github.com/Tomosnuclearbombos/nuclear-option-soundlimit/releases/latest) and put it in `BepInEx/plugins/`.
3. Start the game. `BepInEx/LogOutput.log` shows a line like `sounds at once 64 -> 255, tracked 512 -> 1024`.

On Linux with Proton, add `WINEDLLOVERRIDES="winhttp=n,b" %command%` to the game's Steam launch options so BepInEx loads.

The menu music restarts once when the plugin applies the setting. That is normal.

## Settings

`BepInEx/config/tomo.soundlimit.cfg`, made on the first start:

| Setting | Default | What it does |
|---|---|---|
| `[Sounds] AtOnce` | 255 | Sounds that can play at the same time (the game's own value is 64; 255 is Unity's maximum) |
| `[Sounds] Tracked` | 1024 | Sounds the game keeps track of at once, playing or not (the game's own value is 512) |

## Build

Put `BepInEx.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll` and `UnityEngine.AudioModule.dll` from your game and BepInEx folders into a `libs` folder next to `SoundLimit.csproj`, then run `dotnet build -c Release`.

## Licence

GPL 3.0, see [LICENSE](LICENSE).
