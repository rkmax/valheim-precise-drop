using UnityEngine;

namespace PreciseDrop;

/// <summary>
///     Public API for other mods. Uses only BCL types so a caller can bind it by reflection
///     without referencing this assembly. Call it on the Unity main thread.
/// </summary>
public static class DropApi
{
    /// <summary>
    ///     Makes the next drop by the local player land exactly at the world point (x, y, z) with no
    ///     throw, as a drop with the key held does, without the key pressed. One shot: it disarms after
    ///     that drop. Applies the same MaxDistance rule as the key path, measured from the player's eyes.
    ///     Returns null on success, else the reason it was refused.
    /// </summary>
    public static string ArmAt(float x, float y, float z)
    {
        if (float.IsNaN(x) || float.IsInfinity(x) || float.IsNaN(y) || float.IsInfinity(y)
            || float.IsNaN(z) || float.IsInfinity(z))
            return "point is not a finite number";
        return DropState.Arm(new Vector3(x, y, z));
    }

    /// <summary>Cancels a pending <see cref="ArmAt" />.</summary>
    public static void Disarm() => DropState.Disarm();
}
