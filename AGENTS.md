# Btd700 Control GUI

Linux desktop app for the Sennheiser BTD700, built on **Avalonia 11** (Fluent theme) + **.NET 10**. Talks to the headset through [btd700ctl](https://github.com/sobalap/btd700ctl/) — a C library vendored as a git submodule.

## Layout

```
src/Btd700Ctl.Gui/          Avalonia exe (entry point, Program.cs)
src/Btd700Ctl.Interop/      P/Invoke bindings (DllImport "btd700ctl")
vendor/btd700ctl/           C library + hidapi dependency (git submodule)
eu.samk0.btd700ctl.yaml     Flatpak manifest
.github/workflows/          CI: main.yml (build) + flatpak.yml (bundle/release)
```

## Build

Requires **dotnet 10** and **cmake**.

```bash
./tools/build.sh   # compile C lib + publish GUI -> src/.../bin/Release/net10.0
./tools/publish.sh # self-contained publish to dist/, prompt for version
./tools/pack.sh    # tar the dist/ output
```

## Flatpak

Manifest: `eu.samk0.btd700ctl.yaml` (app-id `eu.samk0.btd700ctl`). It builds three things inside the bundle:

1. **hidapi** — vendored module (`libusb/hidapi` v0.14.0, hidraw-only) so the C lib can link it.
2. **libbtd700ctl.so** — built from `vendor/btd700ctl` and copied next to the app (it's imported via P/Invoke, not linked at build time).
3. **the GUI** — `dotnet publish` self-contained into `/app/bin`, offline via `nuget-sources.json`.

Build/test locally:

```bash
flatpak-builder --ccache build-dir eu.samk0.btd700ctl.yaml
flatpak run --window-type=borderless eu.samk0.btd700ctl
```

### CI gotcha

`dotnet restore`/`build` in `main.yml` take **explicit project paths**, never a directory — the CLI rejects both directories (`MSB1003`) and multiple positional projects (`MSB1008`). Interop is pulled in automatically as a `ProjectReference` of the GUI, so restoring/building the GUI alone is enough.

```yaml
- run: dotnet restore src/Btd700Ctl.Gui/Btd700Ctl.Gui.csproj
- run: dotnet build src/Btd700Ctl.Gui/Btd700Ctl.Gui.csproj --configuration Release --no-restore
```

### nuget-sources.json

Committed (generated with `flatpak-dotnet-generator.py`) so the sandboxed CI build has the packages offline. The generator itself is gitignored. Regenerate:

```bash
python3 flatpak-dotnet-generator.py nuget-sources.json src/Btd700Ctl.Gui/Btd700Ctl.Gui.csproj \
  --runtime linux-x64 --freedesktop 26.08 --dotnet 10 --only-arches x86_64
```

## Naming

The project mixes casings (`BTD700` / `btd700` / `Btd700Ctl`). The Flatpak standardizes on one identity:

- app-id: `eu.samk0.btd700ctl`
- command / binary: `btd700ctl-gui` (set via `<AssemblyName>` in the GUI csproj)
- `Btd700.desktop` → `Exec=btd700ctl-gui`, `Icon=eu.samk0.btd700ctl`, `StartupWMClass=btd700ctl-gui`

## Commit guidelines

- **Imperative mood**, **capitalized** first word, short.
- One logical change per commit.
- Examples: `Add Flatpak packaging`, `Update interop to net10`, `Fix CI restore/build path`.

## Gotchas

- HID access needs root/udev rules (see btd700ctl README); the app starts fine without a device but device calls fail.
- `libbtd700ctl.so` must sit next to the app binary — the manifest copies it into `/app/bin`.
- Config lives in `.config/Btd700Ctl` (persisted by `--persist`).
