using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace PreciseDrop;

// Draws eat-range rings and the drop marker while the PreciseDrop key is held.
// Idle cost when the key is not held: one key check per frame.
internal class EatRangeOverlay : MonoBehaviour
{
    private const float RefreshInterval = 0.5f;
    private const int Segments = 48;
    private const float RingWidth = 0.08f;
    private const float MarkerRadius = 0.3f;
    private const float Lift = 0.1f;

    private static readonly Color Hungry = new Color(1f, 0.45f, 0.15f, 1f);
    private static readonly Color Fed = new Color(0.2f, 1f, 0.3f, 1f);
    private static readonly Color NoTameable = new Color(0.3f, 0.8f, 1f, 1f);
    private static readonly Color MarkerColor = new Color(1f, 1f, 1f, 1f);
    private static readonly Color MarkerEaten = new Color(0.2f, 1f, 0.3f, 1f);
    private static readonly Color MarkerIgnored = new Color(0.55f, 0.55f, 0.55f, 1f);

    // The item being dragged in the inventory; private in the game.
    private static readonly AccessTools.FieldRef<InventoryGui, ItemDrop.ItemData> DragItem =
        AccessTools.FieldRefAccess<InventoryGui, ItemDrop.ItemData>("m_dragItem");

    private class Ring
    {
        public LineRenderer Line;
        public MonsterAI Ai;
        public Tameable Tame;
        public float Radius;
    }

    private readonly Dictionary<Character, Ring> _rings = new Dictionary<Character, Ring>();
    private readonly HashSet<Character> _seen = new HashSet<Character>();
    private readonly List<Character> _stale = new List<Character>();
    private Material _material;
    private LineRenderer _marker;
    private float _nextRefresh;
    private bool _shown;

    private void Update()
    {
        Player player = Player.m_localPlayer;
        if (!Plugin.Enabled.Value || player == null || !ZInput.GetKey(Plugin.Key.Value, false))
        {
            if (_shown)
                Clear();
            return;
        }
        _shown = true;

        if (Plugin.ShowEatRange.Value)
            UpdateRings(player);
        else if (_rings.Count > 0)
            ClearRings();

        UpdateMarker(player);
    }

    private void UpdateRings(Player player)
    {
        if (Time.unscaledTime >= _nextRefresh)
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            Refresh(player);
        }

        foreach (KeyValuePair<Character, Ring> pair in _rings)
        {
            if (pair.Key == null)
                continue;
            Vector3 p = pair.Key.transform.position;
            pair.Value.Line.transform.position = new Vector3(p.x, p.y + Lift, p.z);
        }
    }

    private void Refresh(Player player)
    {
        float range = Plugin.ShowRangeRadius.Value;
        Vector3 origin = player.transform.position;
        _seen.Clear();

        foreach (Character c in Character.GetAllCharacters())
        {
            if (c == null || c.IsDead() || Utils.DistanceXZ(c.transform.position, origin) > range)
                continue;

            if (!_rings.TryGetValue(c, out Ring ring))
            {
                MonsterAI ai = c.GetComponent<MonsterAI>();
                if (ai == null || ai.m_consumeItems == null || ai.m_consumeItems.Count == 0)
                    continue;
                ring = new Ring { Ai = ai, Tame = c.GetComponent<Tameable>(), Line = NewLine("PreciseDrop_EatRing") };
                _rings[c] = ring;
            }

            // BaseAI.MoveTo succeeds below Max(dist, 0.5) horizontally when not running.
            float radius = Mathf.Max(ring.Ai.m_consumeRange, 0.5f);
            if (radius != ring.Radius)
            {
                ring.Radius = radius;
                SetCircle(ring.Line, radius);
            }

            Color color = ring.Tame == null ? NoTameable : ring.Tame.IsHungry() ? Hungry : Fed;
            ring.Line.startColor = color;
            ring.Line.endColor = color;
            _seen.Add(c);
        }

        _stale.Clear();
        foreach (Character c in _rings.Keys)
            if (c == null || !_seen.Contains(c))
                _stale.Add(c);
        foreach (Character c in _stale)
        {
            Destroy(_rings[c].Line.gameObject);
            _rings.Remove(c);
        }
    }

    private void UpdateMarker(Player player)
    {
        if (DropState.TryGetTarget(player, out Vector3 target))
        {
            if (_marker == null)
            {
                _marker = NewLine("PreciseDrop_Marker");
                SetCircle(_marker, MarkerRadius);
            }
            Color color = MarkerColorAt(target);
            _marker.startColor = color;
            _marker.endColor = color;
            _marker.transform.position = target + Vector3.up * 0.02f;
            _marker.gameObject.SetActive(true);
        }
        else if (_marker != null)
        {
            _marker.gameObject.SetActive(false);
        }
    }

    // Green if a hungry animal that eats the dragged item would reach the point, grey if none,
    // white while the item is unknown (nothing dragged) or the rings are off.
    private Color MarkerColorAt(Vector3 point)
    {
        ItemDrop.ItemData item = InventoryGui.instance != null ? DragItem(InventoryGui.instance) : null;
        if (item == null || !Plugin.ShowEatRange.Value)
            return MarkerColor;

        foreach (KeyValuePair<Character, Ring> pair in _rings)
        {
            Ring ring = pair.Value;
            if (pair.Key == null || (ring.Tame != null && !ring.Tame.IsHungry()))
                continue;
            if (Utils.DistanceXZ(pair.Key.transform.position, point) > ring.Radius)
                continue;
            foreach (ItemDrop food in ring.Ai.m_consumeItems)
                if (food != null && food.m_itemData.m_shared.m_name == item.m_shared.m_name)
                    return MarkerEaten;
        }
        return MarkerIgnored;
    }

    private LineRenderer NewLine(string name)
    {
        if (_material == null)
        {
            // Same shaders BallisticLock draws its trajectory with in this game.
            Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
            _material = new Material(shader);
            if (_material.HasProperty("_ZTest"))
                _material.SetInt("_ZTest", 8);
            if (_material.HasProperty("_ZWrite"))
                _material.SetInt("_ZWrite", 0);
            if (_material.HasProperty("_Cull"))
                _material.SetInt("_Cull", 0);
            _material.renderQueue = 4000;
        }

        var go = new GameObject(name);
        // Flat on the ground: the ribbon lies in the local XY plane, turned to face up.
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = _material;
        line.useWorldSpace = false;
        line.loop = true;
        line.alignment = LineAlignment.TransformZ;
        line.widthMultiplier = RingWidth;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        line.positionCount = Segments;
        return line;
    }

    private static void SetCircle(LineRenderer line, float radius)
    {
        for (int i = 0; i < Segments; i++)
        {
            float a = i * Mathf.PI * 2f / Segments;
            line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }
    }

    private void ClearRings()
    {
        foreach (Ring ring in _rings.Values)
            if (ring.Line != null)
                Destroy(ring.Line.gameObject);
        _rings.Clear();
    }

    private void Clear()
    {
        ClearRings();
        if (_marker != null)
            Destroy(_marker.gameObject);
        _marker = null;
        _nextRefresh = 0f;
        _shown = false;
    }

    private void OnDestroy()
    {
        Clear();
        if (_material != null)
            Destroy(_material);
    }
}
