#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Tools > Import Building Tiles
// Sets pixel-art import settings on every PNG in Assets/Sprites/BuildingTiles
// and creates a Tile asset for each one in Assets/Sprites/BuildingTiles/TileAssets.
public static class BuildingTileImporter
{
    const string Root = "Assets/Art/Environment/Tileset/BuildingTiles";

    [MenuItem("Tools/Import Building Tiles")]
    static void Run()
    {
        if (!AssetDatabase.IsValidFolder(Root)) { Debug.LogError("Folder not found: " + Root); return; }
        string tileDir = Root + "/TileAssets";
        if (!AssetDatabase.IsValidFolder(tileDir)) AssetDatabase.CreateFolder(Root, "TileAssets");

        var pngs = AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Walls", Root + "/Roofs" });
        foreach (var guid in pngs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 32;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            string tilePath = tileDir + "/" + Path.GetFileNameWithoutExtension(path) + ".asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (tile == null) { tile = ScriptableObject.CreateInstance<Tile>(); AssetDatabase.CreateAsset(tile, tilePath); }
            tile.sprite = sprite;
            EditorUtility.SetDirty(tile);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Building tiles imported: " + pngs.Length);
    }
}
#endif
