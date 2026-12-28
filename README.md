# AL-62 Goliath

The AL-62 is the attack version of RValeWorks’ Goliath helicopter for Nuclear Option. It adds an armoured tandem cockpit with ejection seats, a 35 mm chin gun and ten wing pylons while keeping a cargo hold for vehicles up to 40 tonnes.

[Download AL-62 Goliath 1.0.1](https://github.com/su30smr771n011m/AL-62-Goliath/releases/latest) for Nuclear Option 0.35.4 on Windows x64 with BepInEx 5.

## Installation

Close the game. If you used a test build, move the old `AL62` folder out of `BepInEx/plugins` first. Extract the `com.rvaleworks.al62.goliath` folder from the release ZIP into `BepInEx/plugins`. The [VL-62](https://github.com/su30smr771n011m/VL-62-Goliath) can stay installed. The AL-62 runs independently.

Read the [flight and weapons guide](README.txt) or see the [test results and known limitations](RELEASE.md). Multiplayer is untested.

## How the AL-62 is built at runtime

**No stock Nuclear Option assets are included in the download or this repository.** The plugin builds the AL-62 at runtime from original artwork and parts it reads from your installed game. It reshapes the VL-49, UH-90, SAH-46 and AB-4 parts in memory and mixes the paint when a livery first appears. The assembly instructions in `AL62.mesh` and `paint.bin` require those game assets. No game files are changed. [ASSET_RIGHTS.md](ASSET_RIGHTS.md) lists what is ours and what comes from the game. [BUILD.md](BUILD.md) explains how it works.

## Source

The complete source is in [`src`](src), the project file is [`Goliath.csproj`](Goliath.csproj). Build notes and file formats are in [BUILD.md](BUILD.md).

## License and AI

The [MIT licence](LICENSE) covers the code, DLL and documentation. [Separate terms](LICENSING.md) apply to the artwork. [PROVENANCE.md](PROVENANCE.md) describes the substantial use of AI in development.

## Attribution

This project is an unofficial community modification and is not affiliated with, sponsored by, or endorsed by Shockfront Studios Pty Ltd. Original Nuclear Option assets, vehicle designs, audio, and code are Copyright Shockfront Studios Pty Ltd 2026. All rights reserved. Nuclear Option, the Nuclear Option logo, Shockfront Studios, the Shockfront Studios logo, and all associated logos, illustrations, images, names, vehicles, aircraft, locations, weapons, characters, and the distinctive likeness thereof, are either ® or ™, and/or © Shockfront Studios Pty Ltd, variably registered around the world. Developed and published by Shockfront Studios Pty Ltd. All other trademarks, logos, and copyrights are property of their respective owners.
