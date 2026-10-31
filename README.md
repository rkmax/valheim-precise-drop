# PreciseDrop

A Valheim BepInEx mod. Hold a key while you drop an item and it lands exactly where your crosshair points.

The item stops there with no throw. Without the key, drops work as in vanilla.

If the crosshair point is farther than `MaxDistance`, you see a short message and the drop is vanilla.

## Eat range rings

While you hold the key, a ring is drawn on the ground around each nearby animal that eats dropped food. The ring radius is the distance at which the animal eats the item. A small white ring shows where a precise drop would land. Let go of the key and everything disappears.

Ring colours:

- Orange: tameable and hungry.
- Green: tameable and fed.
- Blue: not tameable (it eats, but has no hunger state).

## Config

File: `BepInEx/config/rkmax.precisedrop.cfg`, section `General`.

- `Key`: key to hold while dropping. Default `H`.
- `MaxDistance`: farthest point that counts, in metres. Default `5`.
- `Enabled`: turn the mod on or off. Default `true`.
- `ShowEatRange`: draw the rings while the key is held. Default `true`.
- `ShowRangeRadius`: only animals within this many metres get a ring. Default `30`.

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
