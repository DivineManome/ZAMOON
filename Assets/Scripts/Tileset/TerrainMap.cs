using UnityEngine;

// Tile ids: 0 Water, 1 Metal, 2 Dirt, 3 Grass
[ExecuteAlways]
public class TerrainMap : MonoBehaviour
{
    public int width = 32;
    public int height = 32;
    public float pixelsPerTile = 32;
    [Tooltip("Keeps the quad on whole world units so tile edges line up with Unity's grid.")]
    public bool snapToGrid = true;

    [Header("Expand map (tiles to add on each side)")]
    public int addLeft;
    public int addRight;
    public int addUp;
    public int addDown;
    [Tooltip("Tick this to apply the numbers above. It unticks itself.")]
    public bool expandNow;

    [HideInInspector] public byte[] ids;   // the map, saved with the scene
    [HideInInspector] public Vector2Int origin; // tile position of the map's bottom-left corner (keeps shader details in place)
    [HideInInspector] public int idsW, idsH; // size that 'ids' was saved at (so resizing can keep your painting)

    Texture2D map;
    Color32[] pixels;
    MaterialPropertyBlock block;

    // Shared with ReflectionSprite.shader so reflections can tell which pixels are metal.
    static readonly int MapTexId = Shader.PropertyToID("_TerrainMapTex");
    static readonly int MapSizeId = Shader.PropertyToID("_TerrainMapSize");
    static readonly int BottomLeftId = Shader.PropertyToID("_TerrainBL");
    static readonly int ParamsId = Shader.PropertyToID("_TerrainParams");

    void OnEnable()
    {
        Refresh();
#if UNITY_EDITOR
        UnityEditor.Undo.undoRedoPerformed += Refresh;
#endif
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.Undo.undoRedoPerformed -= Refresh;
#endif
        if (map != null) DestroyImmediate(map);
    }

    void Update()
    {
        if (map == null || map.width != width || map.height != height) Refresh();
        else { SnapPosition(); PushGlobals(); }
    }

    // Publishes the map to all shaders (the quad can move, so this runs every frame).
    void PushGlobals()
    {
        if (map == null) return;
        float wobble = -0.05f, bottomWobble = 0.38f;
        var rend = GetComponent<MeshRenderer>();
        var mat = rend != null ? rend.sharedMaterial : null;
        if (mat != null)
        {
            if (mat.HasProperty("_Wobble")) wobble = mat.GetFloat("_Wobble");
            if (mat.HasProperty("_BottomWobble")) bottomWobble = mat.GetFloat("_BottomWobble");
        }
        Vector3 p = transform.position;
        Shader.SetGlobalTexture(MapTexId, map);
        Shader.SetGlobalVector(MapSizeId, new Vector4(width, height, 0, 0));
        Shader.SetGlobalVector(BottomLeftId, new Vector4(p.x - width / 2f, p.y - height / 2f, 0, 0));
        Shader.SetGlobalVector(ParamsId, new Vector4(wobble, bottomWobble, pixelsPerTile, 0));
    }

    // The quad is centered on its position. With an even width the center must be on a whole unit,
    // with an odd width on a half unit, otherwise tile edges drift off the grid.
    void SnapPosition()
    {
        if (!snapToGrid) return;
        Vector3 p = transform.position;
        Vector3 q = new Vector3(SnapAxis(p.x, width), SnapAxis(p.y, height), p.z);
        if (q != p) transform.position = q;
    }

    static float SnapAxis(float v, int size)
    {
        float half = (size % 2) * 0.5f;
        return Mathf.Round(v - half) + half;
    }

#if UNITY_EDITOR
    // Runs when you change Width / Height / Pixels Per Tile in the inspector.
    void OnValidate()
    {
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            if (expandNow)
            {
                expandNow = false;
                UnityEditor.Undo.RecordObject(this, "Expand map");
                UnityEditor.Undo.RecordObject(transform, "Expand map");
                Expand(addLeft, addRight, addDown, addUp);
                addLeft = addRight = addUp = addDown = 0;
                UnityEditor.EditorUtility.SetDirty(this);
            }
            else Refresh();
        };
    }
#endif

    public void Refresh()
    {
        EnsureIds();

        if (map == null || map.width != width || map.height != height)
        {
            if (map != null) DestroyImmediate(map);
            map = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
            map.filterMode = FilterMode.Point;
            map.wrapMode = TextureWrapMode.Clamp;
            map.hideFlags = HideFlags.HideAndDontSave;
            pixels = new Color32[width * height];
        }

        for (int i = 0; i < ids.Length; i++)
            pixels[i] = new Color32(ids[i], 0, 0, 255);
        map.SetPixels32(pixels);
        map.Apply();

        var rend = GetComponent<MeshRenderer>();
        if (block == null) block = new MaterialPropertyBlock();
        rend.GetPropertyBlock(block);
        block.SetTexture("_MapTex", map);
        block.SetVector("_MapSize", new Vector4(width, height, 0, 0));
        block.SetVector("_Origin", new Vector4(origin.x, origin.y, 0, 0));
        block.SetFloat("_PPU", pixelsPerTile);
        rend.SetPropertyBlock(block);

        SnapPosition();

        // 1 tile = 1 world unit, so the quad is always exactly width x height units.
        // Don't scale this object by hand.
        transform.localScale = new Vector3(width, height, 1);

        PushGlobals();
    }

    // Makes sure 'ids' matches width x height. If you typed a new Width/Height directly,
    // the old map stays put and the new space is added to the right / top.
    void EnsureIds()
    {
        if (ids != null && ids.Length == width * height && idsW == width && idsH == height) return;
        if (ids != null && idsW == 0 && idsH == 0 && ids.Length == width * height) { idsW = width; idsH = height; return; }
        Resize(width, height, 0, 0);
    }

    // Add tiles on any side. Existing tiles do not move in the world.
    public void Expand(int left, int right, int down, int up)
    {
        EnsureIds();
        Resize(Mathf.Max(1, width + left + right), Mathf.Max(1, height + down + up), left, down);
        Refresh();
    }

    // Copies the old map into a new one of size newW x newH. The old map's bottom-left tile
    // lands at (offX, offY) in the new map, and the quad moves so every old tile stays in place.
    void Resize(int newW, int newH, int offX, int offY)
    {
        var n = new byte[newW * newH];
        int oldW = idsW, oldH = idsH;

        if (ids != null && oldW > 0 && oldH > 0 && ids.Length == oldW * oldH)
        {
            for (int y = 0; y < oldH; y++)
            {
                int ny = y + offY;
                if (ny < 0 || ny >= newH) continue;
                for (int x = 0; x < oldW; x++)
                {
                    int nx = x + offX;
                    if (nx < 0 || nx >= newW) continue;
                    n[ny * newW + nx] = ids[y * oldW + x];
                }
            }

            // keep old tiles at the same world position
            Vector3 oldBL = transform.position - new Vector3(oldW / 2f, oldH / 2f, 0f);
            Vector3 newBL = oldBL - new Vector3(offX, offY, 0f);
            transform.position = newBL + new Vector3(newW / 2f, newH / 2f, 0f);
            origin -= new Vector2Int(offX, offY);
        }

        ids = n;
        idsW = width = newW;
        idsH = height = newH;
    }

    public Vector2Int WorldToTile(Vector3 world)
    {
        int x = Mathf.FloorToInt(world.x - (transform.position.x - width / 2f));
        int y = Mathf.FloorToInt(world.y - (transform.position.y - height / 2f));
        return new Vector2Int(x, y);
    }

    // paints a brush-sized area. returns true if anything changed
    public bool Paint(int tx, int ty, byte id, int brush)
    {
        bool changed = false;
        int r = brush - 1;
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                int x = tx + dx, y = ty + dy;
                if (x < 0 || y < 0 || x >= width || y >= height) continue;
                if (ids[y * width + x] == id) continue;
                ids[y * width + x] = id;
                changed = true;
            }
        if (changed) Refresh();
        return changed;
    }

    public void FillAll(byte id)
    {
        for (int i = 0; i < ids.Length; i++) ids[i] = id;
        Refresh();
    }

    // Random map using ids 0-3 (water, metal, dirt, grass).
    public void Randomize()
    {
        float offset = Random.Range(0f, 1000f);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.15f + offset, y * 0.15f + offset);
                n = Mathf.Clamp01((n - 0.25f) / 0.5f);
                ids[y * width + x] = (byte)Mathf.Min(Mathf.FloorToInt(n * 4f), 3);
            }
        Refresh();
    }

    // use from other scripts while playing
    public void SetTile(int x, int y, byte id)
    {
        ids[y * width + x] = id;
        Refresh();
    }
}