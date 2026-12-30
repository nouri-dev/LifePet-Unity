using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace LifePet.UnityShell
{
    // Loads Lux PNGs directly from StreamingAssets at runtime
    // (Texture2D.LoadImage), the same lesson as the Godot shell's
    // import-cache bug: no editor import settings, no .meta pivot
    // setup, the project works on first Play with zero manual steps.
    // Sprites are built on the shared 512x512 canvas, feet baseline
    // y=492, so rig pivots from rig.json map straight onto them.
    public static class SpriteLoader
    {
        public const float Canvas = 512f;
        public const float Baseline = 492f;
        public const float PixelsPerUnit = 160f; // pet is ~3.2 world units tall

        private static readonly Dictionary<string, Sprite> Cache =
            new Dictionary<string, Sprite>();

        // relativePath under StreamingAssets/lux, e.g. "idle.png",
        // "rig/hat.png", "back.png". pivotPx is in canvas pixels
        // (origin top-left, as in rig.json).
        public static Sprite Load(string relativePath, Vector2 pivotPx)
        {
            string key = relativePath + "@" + pivotPx.x + "," + pivotPx.y;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            string path = Path.Combine(Application.streamingAssetsPath,
                                       "lux", relativePath);
            Sprite sprite = null;
            try
            {
                if (File.Exists(path))
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (texture.LoadImage(bytes))
                    {
                        texture.filterMode = FilterMode.Bilinear;
                        texture.wrapMode = TextureWrapMode.Clamp;
                        var pivot = new Vector2(pivotPx.x / Canvas,
                                                1f - pivotPx.y / Canvas);
                        sprite = Sprite.Create(
                            texture,
                            new Rect(0, 0, texture.width, texture.height),
                            pivot, PixelsPerUnit);
                        sprite.name = relativePath;
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("LifePet: could not load sprite " +
                                 relativePath + ": " + e.Message);
            }
            if (sprite == null)
                Debug.LogWarning("LifePet: sprite missing: " + path);
            Cache[key] = sprite;
            return sprite;
        }

        // Full-canvas state frame, pivot at the feet baseline center.
        public static Sprite LoadFrame(string relativePath)
        {
            return Load(relativePath, new Vector2(Canvas / 2f, Baseline));
        }
    }
}
