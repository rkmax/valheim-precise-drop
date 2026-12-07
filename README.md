# PreciseDrop

Hold `H` while you drop an item and it lands right where your crosshair points, no throw. Good for feeding animals you want to tame.

Without the key, drops work as usual. The point must be within 5 m (`MaxDistance`); farther than that you get a short message and a normal drop.

## Eat range rings

While you hold the key, each nearby animal that eats dropped food gets a ring on the ground: drop food inside it and the animal eats it. A small ring shows where your drop will land.

Ring colours:

- Orange: tameable and hungry.
- Green: tameable and fed.
- Blue: not tameable (it eats, but has no hunger state).

The small landing ring is green if a hungry animal that eats the item you are dragging would reach that point, and grey if none would. It stays white when you are not dragging an item, or when `ShowEatRange` is off.

## Install

Only you need it, nothing on the server. Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `PreciseDrop-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/PreciseDrop.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

## Config

File: `BepInEx/config/rkmax.precisedrop.cfg`, section `General`.

- `Key`: key to hold while dropping. Default `H`.
- `MaxDistance`: farthest point that counts, in metres. Default `5`.
- `Enabled`: turn the mod on or off. Default `true`.
- `ShowEatRange`: draw the rings while the key is held. Default `true`.
- `ShowRangeRadius`: only animals within this many metres get a ring. Default `30`.

## For mod authors

`PreciseDrop.DropApi` is public and uses only BCL types, so you can call it by reflection. Call it on the Unity main thread.

- `string ArmAt(float x, float y, float z)`: the next drop by the local player lands exactly at that world point with no throw, without the key pressed. It disarms after that drop. Returns null on success, else the reason, for example `not_in_game` or `point is beyond MaxDistance (5 m)`. The distance is measured from the player's eyes, as for the key.
- `void Disarm()`: cancels a pending `ArmAt`.

## Build

```sh
dotnet build src/PreciseDrop -c Release -p:Deploy=true   # close the game first
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Original mod: made from scratch, not based on or inspired by any other mod.

## License

[MIT](LICENSE)
