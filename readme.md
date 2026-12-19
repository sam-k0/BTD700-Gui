## BTD700 Control GUI

Aims to be a desktop app for the Sennheiser BTD700 on Linux.
Uses [btd700ctl](https://github.com/sobalap/btd700ctl/) as communication backend.

### Features

- Switching between Standard (HQ) and Gaming mode (Broadcast mode is currently a bit wacky and wip)
- Switching between supported codecs
- Viewing HID device details (Firmware, Serial Number, Manufacturer)

### Setting up non-root access

Please follow the instructions in the [btd700ctl README](https://github.com/sobalap/btd700ctl/tree/747f3d6bcac91bdb36872038225e06eebc93f07a) to set up udev rules.

### Building & Running

> [!NOTE]  
> .NET 10 and cmake are required to build this project.

Run `tools/build.sh` to build the project. This script will compile the source code and generate the necessary binaries.
The buildscript will build the release config by default.

If Cmake fails, clean the build dir: `rm -rf build/native` and try again.

Run the compiled program using `./src/Btd700Ctl.Gui/bin/Release/net10.0/btd700ctl-gui`

### Flatpak

Flatpak releases are published automatically.
Grab the `eu.samk0.btd700ctl.flatpak` bundle from the [releases page](https://github.com/sam-k0/BTD700-Gui/releases) and install it with:

```bash
flatpak install --user eu.samk0.btd700ctl.flatpak
flatpak run eu.samk0.btd700ctl
```

To build the Flatpak locally:

```bash
flatpak-builder --ccache build-dir eu.samk0.btd700ctl.yaml
flatpak run --window-type=borderless eu.samk0.btd700ctl
```

### Publishing

Easily done by running `tools/publish.sh`.

This creates a selfcontained build in `dist/`, which you can pack using `tools/pack.sh`.

Tagging a commit (`v*`) also triggers the CI to build and publish a Flatpak bundle as a GitHub release.

### Credits

- Avalonia UI framework
- btd700ctl (found in vendor/ as submodule)

### AI disclosure

Qwen3.6-27B was used for some tasks, running on my local GPU. 

Specifically for the Interop (P/Invoke) code generation, which would have been pretty tedious by hand.

This was the first real application for my llamacpp setup, if you wanna set it up yourself, check out my guide: [Setting up llamacpp the proper way](https://www.sam-ko.eu/artificial-intelligence/infrastructure-and-apps/setting-up-a-llama.cpp-server-the-proper-way.html)