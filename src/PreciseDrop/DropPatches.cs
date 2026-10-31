using HarmonyLib;
using UnityEngine;

namespace PreciseDrop;

internal static class DropState
{
    // Surface offset along the hit normal so the item rests on the surface, not inside it.
    public const float SurfaceOffset = 0.1f;

    public static bool Active;
    public static Vector3 Target;
    public static ItemDrop Captured;

    private static int _mask;
    private static int Mask => _mask != 0 ? _mask : _mask = LayerMask.GetMask(
        "Default", "static_solid", "Default_small", "piece", "piece_nonsolid", "terrain", "vehicle");

    public static void Reset()
    {
        Active = false;
        Captured = null;
    }

    public static void Begin(Humanoid dropper)
    {
        Reset();
        Player player = Player.m_localPlayer;
        if (!Plugin.Enabled.Value || player == null || dropper != player || GameCamera.instance == null)
            return;
        if (!ZInput.GetKey(Plugin.Key.Value, false))
            return;

        if (TryGetTarget(player, out Vector3 target))
        {
            Target = target;
            Active = true;
        }
        else
        {
            player.Message(MessageHud.MessageType.Center, "Precise drop: nothing in range");
        }
    }

    // Camera ray used by both the real drop and the overlay marker.
    public static bool TryGetTarget(Player player, out Vector3 target)
    {
        target = default;
        if (player == null || GameCamera.instance == null)
            return false;

        Transform cam = GameCamera.instance.transform;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, 50f, Mask, QueryTriggerInteraction.Ignore)
            && Vector3.Distance(player.m_eye.position, hit.point) <= Plugin.MaxDistance.Value)
        {
            target = hit.point + hit.normal * SurfaceOffset;
            return true;
        }
        return false;
    }
}

[HarmonyPatch(typeof(Humanoid), nameof(Humanoid.DropItem),
    typeof(Inventory), typeof(ItemDrop.ItemData), typeof(int))]
internal static class HumanoidDropItemPatch
{
    [HarmonyPrefix]
    private static void Prefix(Humanoid __instance) => DropState.Begin(__instance);

    // Postfix is skipped if the vanilla body throws; the next Begin resets the state anyway.
    [HarmonyPostfix]
    private static void Postfix()
    {
        if (DropState.Active && DropState.Captured != null)
        {
            Rigidbody body = DropState.Captured.GetComponent<Rigidbody>();
            if (body != null)
                body.linearVelocity = Vector3.zero;
        }
        DropState.Reset();
    }
}

[HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.DropItem),
    typeof(ItemDrop.ItemData), typeof(int), typeof(Vector3), typeof(Quaternion))]
internal static class ItemDropDropItemPatch
{
    [HarmonyPrefix]
    private static void Prefix(ref Vector3 position)
    {
        if (DropState.Active)
            position = DropState.Target;
    }

    [HarmonyPostfix]
    private static void Postfix(ItemDrop __result)
    {
        if (DropState.Active)
            DropState.Captured = __result;
    }
}
