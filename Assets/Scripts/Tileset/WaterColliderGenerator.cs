using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(Rigidbody2D), typeof(CompositeCollider2D))]
public class WaterColliderGenerator : MonoBehaviour
{
    [SerializeField] private TerrainMap _terrain;
    [SerializeField] private byte _waterId = 0;

    private void Reset()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static; // stop rigidBody from using gravity
        GetComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons; // set to polygons so it matches correct shape
                                                                                                      // and merges the rectangles into the one shape
    }

#if UNITY_EDITOR
    [ContextMenu("Generate Water Colliders")]
    private void Generate()
    {
        // *** clears boxes left on this object by the old version of the script
        foreach (BoxCollider2D oldBoxCollider in GetComponents<BoxCollider2D>())
        {
            Undo.DestroyObjectImmediate(oldBoxCollider);
        }

        Transform oldHolder = transform.Find("WaterBoxes");
        if (oldHolder != null) { Undo.DestroyObjectImmediate(oldHolder.gameObject); }

        // *** boxes go on a child so they don't flood this object's Inspector; the composite here still merges them
        GameObject holder = new GameObject("WaterBoxes");
        Undo.RegisterCreatedObjectUndo(holder, "Generate Water Colliders");
        holder.transform.SetParent(transform, false);
        holder.layer = gameObject.layer;

        int width = _terrain.width;
        int height = _terrain.height;
        bool[] used = new bool[width * height];
        Vector3 bottomLeft = _terrain.transform.position - new Vector3(width / 2f, height / 2f, 0f);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!IsFreeWater(x, y, used)) { continue; }

                // grow the box right along the water, then up while every tile in the next row is also water
                int w = 1;
                while (x + w < width && IsFreeWater(x + w, y, used)) { w++; }

                int h = 1;
                while (y + h < height && RowIsFreeWater(x, y + h, w, used)) { h++; }

                for (int dy = 0; dy < h; dy++)
                {
                    for (int dx = 0; dx < w; dx++)
                    {
                        used[(y + dy) * width + (x + dx)] = true;
                    }
                }

                BoxCollider2D box = Undo.AddComponent<BoxCollider2D>(holder);
                box.compositeOperation = Collider2D.CompositeOperation.Merge;
                box.offset = holder.transform.InverseTransformPoint(bottomLeft + new Vector3(x + w / 2f, y + h / 2f, 0f));
                box.size = new Vector2(w, h);
            }
        }

        GetComponent<CompositeCollider2D>().GenerateGeometry();
    }

    private bool IsFreeWater(int x, int y, bool[] used)
    {
        int i = y * _terrain.width + x;
        return !used[i] && _terrain.ids[i] == _waterId;
    }

    private bool RowIsFreeWater(int x, int y, int w, bool[] used)
    {
        for (int dx = 0; dx < w; dx++)
        {
            if (!IsFreeWater(x + dx, y, used)) { return false; }
        }
        return true;
    }
#endif
}