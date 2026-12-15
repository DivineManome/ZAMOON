using System.Collections.Generic;
using UnityEngine;

// Put this ONE script on the Player / Enemy prefab root.
// - Reflection: a mirrored copy of every SpriteRenderer under it, shown only on the metal (gray) terrain.
// - Shadow:     a dark ellipse under the feet, on every ground type.
// Both are created in code and updated every frame. Either can be switched off.
public class SpriteReflection : MonoBehaviour
{
    [Header("Feet")]
    [Tooltip("Height of the feet above this object's position, in world units. Use a negative number if the feet are below it.\n" +
             "If the sprite pivot is at the feet, leave this at 0. The yellow line in the Scene view shows the mirror line.")]
    public float feetOffset = 0f;

    [Header("Reflection")]
    public bool reflection = true;
    [Tooltip("Material that uses the Custom/ReflectionSprite shader.")]
    public Material reflectionMaterial;
    [Tooltip("Sprite renderers that should NOT be reflected.")]
    public SpriteRenderer[] ignore;

    [Header("Shadow")]
    public bool shadow = true;
    [Tooltip("Width and height of the shadow in world units (1 unit = 1 tile).")]
    public Vector2 shadowSize = new Vector2(0.9f, 0.35f);
    [Range(0f, 1f)] public float shadowOpacity = 0.35f;
    [Tooltip("Moves the shadow relative to the feet.")]
    public Vector2 shadowOffset = Vector2.zero;
    [Tooltip("Hard pixel-art edge. Untick for a soft blurry edge.")]
    public bool pixelatedShadow = true;

    [Header("Drawing order")]
    [Tooltip("Added to the sorting order of the original sprite. Raise it if the reflection or shadow hides under the terrain.")]
    public int sortingOrderOffset = 0;
    [Tooltip("Pushes the reflection slightly behind the original (further from the camera). The shadow uses half of this.")]
    public float zOffset = 0.01f;

    class Pair { public SpriteRenderer src, refl; }

    readonly List<Pair> pairs = new List<Pair>();
    MaterialPropertyBlock block;
    static readonly int MirrorYId = Shader.PropertyToID("_MirrorY");

    // shadow objects
    Transform shadowTf;
    SpriteRenderer shadowSr, body;
    Texture2D shadowTex;
    Sprite shadowSprite;

    void OnEnable() { Rebuild(); }
    void OnDisable() { Clear(); }

    // Call this if you add or remove SpriteRenderers at runtime (e.g. a new weapon sprite).
    public void Rebuild()
    {
        Clear();
        body = GetComponentInChildren<SpriteRenderer>();
        if (shadow) BuildShadow();
        if (reflection) BuildReflections();
    }

    // ---------------- Reflection ----------------
    void BuildReflections()
    {
        if (reflectionMaterial == null)
        {
            Debug.LogWarning("SpriteReflection on " + name + ": assign a Reflection Material (or untick Reflection).", this);
            return;
        }

        foreach (var s in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (ignore != null && System.Array.IndexOf(ignore, s) >= 0) continue;

            var go = new GameObject(s.name + " (reflection)");
            go.hideFlags = HideFlags.DontSave;
            var r = go.AddComponent<SpriteRenderer>();
            r.sharedMaterial = reflectionMaterial;
            r.enabled = false;
            pairs.Add(new Pair { src = s, refl = r });
        }
    }

    void UpdateReflections(float feetY)
    {
        if (block == null) block = new MaterialPropertyBlock();

        foreach (var p in pairs)
        {
            var s = p.src;
            var r = p.refl;
            if (r == null) continue;

            bool visible = s != null && s.enabled && s.sprite != null && s.gameObject.activeInHierarchy;
            r.enabled = visible;
            if (!visible) continue;

            r.sprite = s.sprite;
            r.flipX = s.flipX;
            r.flipY = s.flipY;
            r.color = s.color;
            r.sortingLayerID = s.sortingLayerID;
            r.sortingOrder = s.sortingOrder + sortingOrderOffset;

            // Mirror across the horizontal line y = feetY.
            Transform st = s.transform;
            Vector3 sp = st.position;
            Vector3 ls = st.lossyScale;
            Transform rt = r.transform;
            rt.position = new Vector3(sp.x, 2f * feetY - sp.y, sp.z + zOffset);
            rt.rotation = Quaternion.Euler(0f, 0f, -st.eulerAngles.z);
            rt.localScale = new Vector3(ls.x, -ls.y, ls.z);

            r.GetPropertyBlock(block);
            block.SetFloat(MirrorYId, feetY);
            r.SetPropertyBlock(block);
        }
    }

    // ---------------- Shadow ----------------
    void BuildShadow()
    {
        int w = pixelatedShadow ? 32 : 64, h = w / 2;
        shadowTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        shadowTex.wrapMode = TextureWrapMode.Clamp;
        shadowTex.filterMode = pixelatedShadow ? FilterMode.Point : FilterMode.Bilinear;
        shadowTex.hideFlags = HideFlags.DontSave;

        var px = new Color32[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float nx = (x + 0.5f) / w * 2f - 1f;
                float ny = (y + 0.5f) / h * 2f - 1f;
                float d = nx * nx + ny * ny;   // 0 in the middle, 1 at the edge
                float a = pixelatedShadow ? (d <= 1f ? 1f : 0f)
                                          : Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.3f, 1f, d));
                px[y * w + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
        shadowTex.SetPixels32(px);
        shadowTex.Apply();

        // pixelsPerUnit makes the sprite 'shadowSize.x' wide; Y is stretched to 'shadowSize.y' with scale.
        shadowSprite = Sprite.Create(shadowTex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w / Mathf.Max(0.01f, shadowSize.x));

        var go = new GameObject(name + " (shadow)");
        go.hideFlags = HideFlags.DontSave;
        shadowTf = go.transform;
        shadowTf.localScale = new Vector3(1f, shadowSize.y / (shadowSize.x * 0.5f), 1f);

        shadowSr = go.AddComponent<SpriteRenderer>();
        shadowSr.sprite = shadowSprite;
        if (body != null) shadowSr.sortingLayerID = body.sortingLayerID;
    }

    void UpdateShadow(float feetY)
    {
        if (shadowTf == null) return;
        Vector3 p = transform.position;
        shadowTf.position = new Vector3(p.x + shadowOffset.x, feetY + shadowOffset.y, p.z + zOffset * 0.5f);
        if (body != null) shadowSr.sortingOrder = body.sortingOrder + sortingOrderOffset;
        shadowSr.color = new Color(1f, 1f, 1f, shadowOpacity);
    }

    // ---------------- Common ----------------
    void Clear()
    {
        foreach (var p in pairs)
            if (p.refl != null) Destroy(p.refl.gameObject);
        pairs.Clear();

        if (shadowTf != null) Destroy(shadowTf.gameObject);
        if (shadowSprite != null) Destroy(shadowSprite);
        if (shadowTex != null) Destroy(shadowTex);
        shadowTf = null; shadowSr = null; shadowSprite = null; shadowTex = null;
    }

    void LateUpdate()
    {
        float feetY = transform.position.y + feetOffset;
        UpdateReflections(feetY);
        UpdateShadow(feetY);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        float y = transform.position.y + feetOffset;
        Gizmos.DrawLine(new Vector3(transform.position.x - 0.75f, y, transform.position.z),
                        new Vector3(transform.position.x + 0.75f, y, transform.position.z));
    }
}
