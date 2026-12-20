# Polytopia Map Maker
![](https://img.shields.io/github/downloads/johnklipi/PolytopiaMapMaker/total)
## Requirements

- Polymod

## Installation

### PolyMod

Download PolyMod Installer from https://polymod.dev/ and install PolyMod.

Download one of our releases https://github.com/johnklipi/PolytopiaMapMaker/releases/latest, and then put it to the `Mods` folder in **the Polytopia root folder**.

Enjoy!

## Development

- `src/` – the mod's code.
- `MapMaker/` – everything else that goes in the mod: `manifest.json`, sprites, `patch.json`, `localization.json` and so on.
  The `version` in `MapMaker/manifest.json` must be plain numbers such as `1.0.0` (no `-pre` suffix).

### Building and testing in the game

Copy `local.props.example` to `local.props` (git ignores it) and set:

| Setting | What it does |
| --- | --- |
| `ModsDir` | The game's `Mods` folder. After each build, the `.dll` and the contents of `MapMaker/` are copied to `<ModsDir>/<ModName>`; the old copy there is deleted first. Empty: no copy. |
| `LaunchGame` | `steam` or `epic` starts the game after the copy. Empty: no start. |
| `ModName` | Name of the mod's folder in `ModsDir`. Empty: `MapMaker`. |

Then run `dotnet build` (or build in your IDE). Without `local.props`, the build only compiles.

Close the game before you build: a running game does not reload the mod.

### Releases

GitHub Actions builds every push and pull request and uploads `MapMaker.polymod` as an artifact.
Raise the `version` in `MapMaker/manifest.json`, then run the workflow by hand (Actions → CI/CD → Run workflow) to make a GitHub release `v<version>` with `MapMaker.polymod` attached.
