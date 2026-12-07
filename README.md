# PreciseDrop

A Valheim BepInEx mod. Hold a key while you drop an item and it lands exactly where your crosshair points.

The item stops there with no throw. Without the key, drops work as in vanilla.

If the crosshair point is farther than `MaxDistance`, you see a short message and the drop is vanilla.

## Eat range rings

While you hold the key, a ring is drawn on the ground around each nearby animal that eats dropped food. The ring radius is the distance at which the animal eats the item. A small ring shows where a precise drop would land. Let go of the key and everything disappears.

Ring colours:

- Orange: tameable and hungry.
- Green: tameable and fed.
- Blue: not tameable (it eats, but has no hunger state).

The small landing ring is green if a hungry animal that eats the item you are dragging would reach that point, and grey if none would. It stays white when you are not dragging an item, or when `ShowEatRange` is off.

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

```
dotnet build src/PreciseDrop -c Release
```

The DLL is `src/PreciseDrop/bin/Release/PreciseDrop.dll`.

## Deploy

Close the game, then:

```
dotnet build src/PreciseDrop -c Release -p:Deploy=true
```

This copies the DLL to `BepInEx/plugins`.

## Credits

Original mod. Written from scratch against Valheim's own code; not based on or inspired by another mod.
