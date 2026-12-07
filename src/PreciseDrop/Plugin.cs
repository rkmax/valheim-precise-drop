using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace PreciseDrop;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.precisedrop";
    public const string Name = "PreciseDrop";
    public const string Version = "1.0.0";

    internal static ConfigEntry<KeyCode> Key;
    internal static ConfigEntry<float> MaxDistance;
    internal static ConfigEntry<bool> Enabled;
    internal static ConfigEntry<bool> ShowEatRange;
    internal static ConfigEntry<float> ShowRangeRadius;

    private void Awake()
    {
        Key = Config.Bind("General", "Key", KeyCode.H,
            "Hold this key while dropping an item to drop it at the crosshair point.");
        MaxDistance = Config.Bind("General", "MaxDistance", 5f,
            "Farthest crosshair point, in metres from your eyes, that counts. Beyond it the drop is vanilla.");
        Enabled = Config.Bind("General", "Enabled", true, "Turns the precise drop on or off.");
        ShowEatRange = Config.Bind("General", "ShowEatRange", true,
            "While the key is held, draw rings showing how close nearby creatures must be to a dropped item to eat it.");
        ShowRangeRadius = Config.Bind("General", "ShowRangeRadius", 30f,
            "Creatures farther than this, in metres, get no ring.");

        new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
        gameObject.AddComponent<EatRangeOverlay>();
    }
}
