using UnityEditor;
using UnityEngine;

// Automatically sets sensible import settings for everything under Assets/Art:
// Sprite type, no mipmaps, no compression, and 9-slice borders for the stretchable UI pieces.
public class ArtImportSettings : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art")) return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        bool stretchable = file == "button" || file == "button_pressed" || file == "panel" || file == "input_field";
        if (assetPath.StartsWith("Assets/Art/UI") && stretchable)
            importer.spriteBorder = new Vector4(24, 24, 24, 24); // left, bottom, right, top
    }
}