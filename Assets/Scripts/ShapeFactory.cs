using UnityEngine;

namespace LifePet.UnityShell
{
    // Code-built shapes for the house (no binary assets): a white quad
    // sprite tinted per use, a soft ellipse for shadows/glow/eyelids,
    // and triangle meshes for roof/hills/curtains. Same approach as
    // the Godot house, which is also drawn from nodes/polygons.
    public static class ShapeFactory
    {
        private static Sprite _quad;
        private static Sprite _ellipse;
        private static Sprite _softDisc;

        public static Sprite QuadSprite()
        {
            if (_quad != null) return _quad;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            _quad = Sprite.Create(tex, new Rect(0, 0, 4, 4),
                                  new Vector2(0.5f, 0.5f), 4f);
            return _quad;
        }

        public static Sprite EllipseSprite()
        {
            if (_ellipse != null) return _ellipse;
            _ellipse = MakeDisc(64, 0.92f, 1f);
            return _ellipse;
        }

        // Radial falloff disc for lamp glow and contact shadows.
        public static Sprite SoftDiscSprite()
        {
            if (_softDisc != null) return _softDisc;
            _softDisc = MakeDisc(128, 0f, 1f);
            return _softDisc;
        }

        private static Sprite MakeDisc(int size, float hardEdge, float maxAlpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float center = (size - 1) / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = d >= 1f ? 0f
                    : hardEdge > 0f
                        ? (d <= hardEdge ? maxAlpha
                           : maxAlpha * (1f - (d - hardEdge) / (1f - hardEdge)))
                        : maxAlpha * (1f - d) * (1f - d);
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Bilinear;
            return Sprite.Create(tex, new Rect(0, 0, size, size),
                                 new Vector2(0.5f, 0.5f), size);
        }

        public static GameObject Quad(Transform parent, string name,
            float x, float y, float w, float h, Color color, int order,
            float rotationZ = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            go.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = QuadSprite();
            renderer.color = color;
            renderer.sortingOrder = order;
            return go;
        }

        public static GameObject Ellipse(Transform parent, string name,
            float x, float y, float w, float h, Color color, int order,
            bool soft = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, 0f);
            go.transform.localScale = new Vector3(w, h, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = soft ? SoftDiscSprite() : EllipseSprite();
            renderer.color = color;
            renderer.sortingOrder = order;
            return go;
        }

        public static GameObject Triangle(Transform parent, string name,
            Vector2 a, Vector2 b, Vector2 c, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mesh = new Mesh();
            mesh.vertices = new[]
            {
                new Vector3(a.x, a.y, 0f),
                new Vector3(b.x, b.y, 0f),
                new Vector3(c.x, c.y, 0f)
            };
            mesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up };
            mesh.triangles = new[] { 0, 1, 2 };
            mesh.RecalculateBounds();
            var filter = go.AddComponent<MeshFilter>();
            filter.mesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.material.color = color;
            renderer.sortingOrder = order;
            return go;
        }
    }
}
