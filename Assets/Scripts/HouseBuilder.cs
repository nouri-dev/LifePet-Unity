using UnityEngine;

namespace LifePet.UnityShell
{
    // The 2D house, built in code at the same detail level as the
    // Godot house: perspective-ish room, window with sky/sun/hills and
    // pleated curtains, door with frame/handle/paw mat, bed with
    // blanket and pillow, bookshelf with varied books and a clock,
    // patterned rug, lamp with breathing glow, plant, picture, food
    // bowl, sunbeam and contact shadows. World: x in [-8.6, 8.6],
    // floor line y = -3.1, wall top y = 4.9 (camera ortho size 5.2).
    public sealed class HouseBuilder : MonoBehaviour
    {
        public const float FloorY = -3.1f;
        public const float DoorX = 6.4f;
        public const float HomeX = -0.6f;

        private SpriteRenderer _lampGlow;
        private float _time;

        private static Color C(float r, float g, float b, float a = 1f)
        {
            return new Color(r, g, b, a);
        }

        public void Build()
        {
            Transform t = transform;

            // Back wall + wallpaper stripes + wainscot.
            ShapeFactory.Quad(t, "wall", 0f, 0.9f, 17.4f, 8.2f,
                C(0.36f, 0.30f, 0.52f), -100);
            for (int i = 0; i < 17; i++)
                ShapeFactory.Quad(t, "wall-stripe", -8f + i, 2.2f, 0.42f, 5.4f,
                    C(0.40f, 0.34f, 0.58f), -99);
            ShapeFactory.Quad(t, "wainscot", 0f, -1.55f, 17.4f, 2.1f,
                C(0.24f, 0.18f, 0.38f), -98);
            ShapeFactory.Quad(t, "wainscot-trim", 0f, -0.48f, 17.4f, 0.12f,
                C(0.85f, 0.68f, 0.35f), -97);

            // Side walls + ceiling beams.
            ShapeFactory.Triangle(t, "wall-left",
                new Vector2(-8.7f, 5f), new Vector2(-7.4f, 4.2f),
                new Vector2(-7.4f, -3.1f), C(0.30f, 0.25f, 0.46f), -96);
            ShapeFactory.Triangle(t, "wall-left-low",
                new Vector2(-8.7f, 5f), new Vector2(-7.4f, -3.1f),
                new Vector2(-8.7f, -3.1f), C(0.30f, 0.25f, 0.46f), -96);
            ShapeFactory.Triangle(t, "wall-right",
                new Vector2(8.7f, 5f), new Vector2(7.4f, -3.1f),
                new Vector2(7.4f, 4.2f), C(0.30f, 0.25f, 0.46f), -96);
            ShapeFactory.Triangle(t, "wall-right-low",
                new Vector2(8.7f, 5f), new Vector2(8.7f, -3.1f),
                new Vector2(7.4f, -3.1f), C(0.30f, 0.25f, 0.46f), -96);
            for (int i = 0; i < 4; i++)
                ShapeFactory.Quad(t, "beam", -5.4f + i * 3.6f, 4.72f,
                    0.34f, 0.55f, C(0.32f, 0.20f, 0.13f), -95);

            // Plank floor with converging seams + baseboard.
            ShapeFactory.Quad(t, "floor", 0f, -4.05f, 17.4f, 1.95f,
                C(0.45f, 0.30f, 0.18f), -94);
            for (int i = 0; i < 13; i++)
            {
                float x = -7.8f + i * 1.3f;
                ShapeFactory.Quad(t, "plank-seam", x, -4.05f, 0.05f, 1.95f,
                    C(0.36f, 0.23f, 0.13f), -93, x * 1.6f);
            }
            ShapeFactory.Quad(t, "floor-line", 0f, -3.62f, 17.4f, 0.05f,
                C(0.36f, 0.23f, 0.13f), -93);
            ShapeFactory.Quad(t, "baseboard", 0f, -3.02f, 17.4f, 0.18f,
                C(0.85f, 0.68f, 0.35f), -92);

            BuildWindow(t);
            BuildDoor(t);
            BuildBed(t);
            BuildBookshelf(t);
            BuildRug(t);
            BuildLamp(t);
            BuildPlant(t);
            BuildPictureAndClock(t);

            // Food bowl near the rug.
            ShapeFactory.Ellipse(t, "bowl-shadow", 2.1f, FloorY + 0.03f,
                1.0f, 0.16f, C(0f, 0f, 0f, 0.25f), -60, soft: true);
            ShapeFactory.Ellipse(t, "bowl", 2.1f, FloorY + 0.14f,
                0.95f, 0.34f, C(0.15f, 0.55f, 0.60f), -20);
            ShapeFactory.Ellipse(t, "bowl-food", 2.1f, FloorY + 0.22f,
                0.72f, 0.22f, C(0.85f, 0.55f, 0.25f), -19);
        }

        private void BuildWindow(Transform t)
        {
            const float x = -4.6f, y = 2.5f;
            ShapeFactory.Quad(t, "window-frame", x, y, 3.3f, 3.1f,
                C(0.55f, 0.38f, 0.22f), -90);
            ShapeFactory.Quad(t, "sky", x, y, 2.95f, 2.75f,
                C(0.55f, 0.80f, 0.95f), -89);
            ShapeFactory.Ellipse(t, "sun", x - 0.85f, y + 0.85f, 0.75f, 0.75f,
                C(1f, 0.88f, 0.40f), -88);
            ShapeFactory.Ellipse(t, "sun-glow", x - 0.85f, y + 0.85f,
                1.7f, 1.7f, C(1f, 0.90f, 0.50f, 0.35f), -88, soft: true);
            ShapeFactory.Triangle(t, "hill-left",
                new Vector2(x - 1.48f, y - 1.38f), new Vector2(x - 0.2f, y - 0.25f),
                new Vector2(x + 0.9f, y - 1.38f), C(0.35f, 0.68f, 0.38f), -87);
            ShapeFactory.Triangle(t, "hill-right",
                new Vector2(x - 0.4f, y - 1.38f), new Vector2(x + 0.75f, y - 0.45f),
                new Vector2(x + 1.48f, y - 1.38f), C(0.28f, 0.58f, 0.32f), -86);
            // Tree + flowers outside.
            ShapeFactory.Quad(t, "tree-trunk", x + 1.05f, y - 0.85f,
                0.14f, 0.7f, C(0.40f, 0.26f, 0.15f), -85);
            ShapeFactory.Ellipse(t, "tree-top", x + 1.05f, y - 0.25f,
                0.85f, 0.95f, C(0.22f, 0.55f, 0.30f), -85);
            var flowerColors = new[]
            {
                C(0.95f, 0.45f, 0.60f), C(0.98f, 0.80f, 0.30f),
                C(0.70f, 0.55f, 0.95f), C(0.95f, 0.45f, 0.60f)
            };
            for (int i = 0; i < flowerColors.Length; i++)
                ShapeFactory.Ellipse(t, "flower", x - 1.1f + i * 0.55f,
                    y - 1.18f, 0.16f, 0.16f, flowerColors[i], -84);
            // Cross bars + sill.
            ShapeFactory.Quad(t, "window-bar-v", x, y, 0.10f, 2.75f,
                C(0.55f, 0.38f, 0.22f), -83);
            ShapeFactory.Quad(t, "window-bar-h", x, y, 2.95f, 0.10f,
                C(0.55f, 0.38f, 0.22f), -83);
            ShapeFactory.Quad(t, "window-sill", x, y - 1.62f, 3.6f, 0.16f,
                C(0.62f, 0.44f, 0.26f), -82);
            // Pleated curtains.
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < 4; i++)
                    ShapeFactory.Quad(t, "curtain",
                        x + side * (1.42f - i * 0.10f), y + 0.25f,
                        0.20f, 3.0f - i * 0.22f,
                        i % 2 == 0 ? C(0.62f, 0.22f, 0.38f)
                                   : C(0.52f, 0.17f, 0.31f),
                        -81, side * (4f + i * 2f));
            ShapeFactory.Quad(t, "curtain-rod", x, y + 1.72f, 3.9f, 0.09f,
                C(0.85f, 0.68f, 0.35f), -80);
            // Sunbeam onto the floor.
            ShapeFactory.Triangle(t, "sunbeam",
                new Vector2(x - 1.2f, y - 1.3f), new Vector2(x + 1.3f, y - 1.3f),
                new Vector2(x + 2.6f, FloorY), C(1f, 0.92f, 0.60f, 0.13f), -70);
            ShapeFactory.Triangle(t, "sunbeam-2",
                new Vector2(x - 1.2f, y - 1.3f), new Vector2(x + 2.6f, FloorY),
                new Vector2(x + 0.4f, FloorY), C(1f, 0.92f, 0.60f, 0.13f), -70);
        }

        private void BuildDoor(Transform t)
        {
            const float x = DoorX;
            ShapeFactory.Quad(t, "door-frame", x, -0.55f, 2.15f, 5.3f,
                C(0.55f, 0.38f, 0.22f), -90);
            ShapeFactory.Quad(t, "door", x, -0.62f, 1.80f, 4.95f,
                C(0.42f, 0.27f, 0.16f), -89);
            for (int i = 0; i < 3; i++)
                ShapeFactory.Quad(t, "door-panel", x, 1.05f - i * 1.55f,
                    1.30f, 1.15f, C(0.37f, 0.23f, 0.13f), -88);
            ShapeFactory.Ellipse(t, "door-knob", x - 0.68f, -0.75f,
                0.20f, 0.20f, C(0.92f, 0.75f, 0.35f), -87);
            // Paw mat + paw prints leading in.
            ShapeFactory.Quad(t, "door-mat", x, FloorY + 0.05f, 2.0f, 0.34f,
                C(0.20f, 0.45f, 0.50f), -65);
            for (int i = 0; i < 4; i++)
            {
                float px = x - 0.7f - i * 0.55f;
                float py = FloorY + 0.10f + (i % 2) * 0.16f;
                ShapeFactory.Ellipse(t, "paw", px, py, 0.20f, 0.14f,
                    C(0f, 0f, 0f, 0.22f), -64);
                ShapeFactory.Ellipse(t, "paw-toe", px - 0.07f, py + 0.11f,
                    0.08f, 0.08f, C(0f, 0f, 0f, 0.22f), -64);
                ShapeFactory.Ellipse(t, "paw-toe", px + 0.07f, py + 0.11f,
                    0.08f, 0.08f, C(0f, 0f, 0f, 0.22f), -64);
            }
        }

        private void BuildBed(Transform t)
        {
            const float x = -5.6f;
            ShapeFactory.Ellipse(t, "bed-shadow", x, FloorY + 0.04f,
                3.6f, 0.35f, C(0f, 0f, 0f, 0.28f), -60, soft: true);
            ShapeFactory.Quad(t, "bed-headboard", x - 1.55f, FloorY + 1.05f,
                0.28f, 2.1f, C(0.42f, 0.27f, 0.16f), -50);
            ShapeFactory.Quad(t, "bed-base", x, FloorY + 0.42f, 3.3f, 0.55f,
                C(0.48f, 0.32f, 0.19f), -49);
            ShapeFactory.Quad(t, "mattress", x, FloorY + 0.82f, 3.25f, 0.34f,
                C(0.94f, 0.90f, 0.82f), -48);
            ShapeFactory.Quad(t, "blanket", x + 0.45f, FloorY + 0.86f,
                2.35f, 0.42f, C(0.30f, 0.55f, 0.75f), -47);
            for (int i = 0; i < 4; i++)
                ShapeFactory.Quad(t, "blanket-fold",
                    x - 0.35f + i * 0.55f, FloorY + 0.88f, 0.10f, 0.40f,
                    C(0.24f, 0.46f, 0.65f), -46, 6f);
            ShapeFactory.Quad(t, "pillow", x - 1.05f, FloorY + 1.02f,
                0.95f, 0.34f, C(0.98f, 0.95f, 0.88f), -46, -4f);
            // Slippers.
            ShapeFactory.Ellipse(t, "slipper", x - 0.5f, FloorY + 0.09f,
                0.42f, 0.16f, C(0.85f, 0.45f, 0.55f), -45);
            ShapeFactory.Ellipse(t, "slipper", x + 0.05f, FloorY + 0.09f,
                0.42f, 0.16f, C(0.85f, 0.45f, 0.55f), -45);
        }

        private void BuildBookshelf(Transform t)
        {
            const float x = 3.6f, baseY = FloorY;
            ShapeFactory.Ellipse(t, "shelf-shadow", x, baseY + 0.04f,
                2.6f, 0.30f, C(0f, 0f, 0f, 0.28f), -60, soft: true);
            ShapeFactory.Quad(t, "shelf", x, baseY + 2.0f, 2.3f, 4.0f,
                C(0.40f, 0.26f, 0.15f), -50);
            var bookColors = new[]
            {
                C(0.80f, 0.30f, 0.30f), C(0.25f, 0.55f, 0.80f),
                C(0.30f, 0.70f, 0.40f), C(0.90f, 0.70f, 0.25f),
                C(0.60f, 0.40f, 0.85f), C(0.90f, 0.50f, 0.25f),
                C(0.30f, 0.75f, 0.75f), C(0.85f, 0.40f, 0.60f)
            };
            var rng = new System.Random(42);
            for (int shelf = 0; shelf < 3; shelf++)
            {
                float shelfY = baseY + 0.75f + shelf * 1.25f;
                ShapeFactory.Quad(t, "shelf-board", x, shelfY - 0.35f,
                    2.05f, 0.12f, C(0.50f, 0.34f, 0.20f), -48);
                float bx = x - 0.92f;
                int book = 0;
                while (bx < x + 0.80f)
                {
                    float w = 0.16f + (float)rng.NextDouble() * 0.14f;
                    float h = 0.62f + (float)rng.NextDouble() * 0.34f;
                    float tilt = (shelf == 1 && book == 5) ? 14f : 0f;
                    ShapeFactory.Quad(t, "book", bx + w / 2f,
                        shelfY - 0.29f + h / 2f, w, h,
                        bookColors[(shelf * 3 + book) % bookColors.Length],
                        -49, tilt);
                    bx += w + 0.035f;
                    book++;
                }
            }
            // Small clock on top shelf area.
            ShapeFactory.Ellipse(t, "shelf-clock", x + 0.72f, baseY + 3.62f,
                0.52f, 0.52f, C(0.95f, 0.92f, 0.85f), -47);
            ShapeFactory.Quad(t, "clock-hand", x + 0.72f, baseY + 3.70f,
                0.05f, 0.20f, C(0.20f, 0.16f, 0.30f), -46, -35f);
            ShapeFactory.Quad(t, "clock-hand", x + 0.80f, baseY + 3.60f,
                0.05f, 0.16f, C(0.20f, 0.16f, 0.30f), -46, 80f);
        }

        private void BuildRug(Transform t)
        {
            const float x = -0.4f;
            ShapeFactory.Ellipse(t, "rug", x, FloorY + 0.10f, 5.6f, 0.85f,
                C(0.55f, 0.22f, 0.38f), -66);
            ShapeFactory.Ellipse(t, "rug-inner", x, FloorY + 0.10f,
                4.7f, 0.62f, C(0.68f, 0.30f, 0.45f), -65);
            ShapeFactory.Ellipse(t, "rug-center", x, FloorY + 0.10f,
                3.4f, 0.42f, C(0.85f, 0.68f, 0.35f), -64);
            for (int i = 0; i < 12; i++)
            {
                float fx = x - 2.75f + i * 0.5f;
                ShapeFactory.Quad(t, "rug-fringe", fx, FloorY - 0.22f,
                    0.07f, 0.30f, C(0.90f, 0.80f, 0.55f), -66);
            }
        }

        private void BuildLamp(Transform t)
        {
            const float x = 1.55f;
            ShapeFactory.Ellipse(t, "lamp-shadow", x, FloorY + 0.04f,
                1.1f, 0.22f, C(0f, 0f, 0f, 0.28f), -60, soft: true);
            ShapeFactory.Quad(t, "lamp-stand", x, FloorY + 1.25f,
                0.12f, 2.5f, C(0.25f, 0.20f, 0.35f), -48);
            ShapeFactory.Ellipse(t, "lamp-base", x, FloorY + 0.08f,
                0.75f, 0.18f, C(0.25f, 0.20f, 0.35f), -47);
            ShapeFactory.Triangle(t, "lamp-shade",
                new Vector2(x - 0.62f, FloorY + 2.45f),
                new Vector2(x + 0.62f, FloorY + 2.45f),
                new Vector2(x + 0.38f, FloorY + 3.25f),
                C(0.98f, 0.78f, 0.42f), -46);
            ShapeFactory.Triangle(t, "lamp-shade-2",
                new Vector2(x - 0.62f, FloorY + 2.45f),
                new Vector2(x + 0.38f, FloorY + 3.25f),
                new Vector2(x - 0.38f, FloorY + 3.25f),
                C(0.98f, 0.78f, 0.42f), -46);
            GameObject glow = ShapeFactory.Ellipse(t, "lamp-glow", x,
                FloorY + 2.75f, 3.4f, 3.4f,
                C(1f, 0.85f, 0.50f, 0.30f), -44, soft: true);
            _lampGlow = glow.GetComponent<SpriteRenderer>();
        }

        private void BuildPlant(Transform t)
        {
            const float x = -7.15f;
            ShapeFactory.Ellipse(t, "plant-shadow", x, FloorY + 0.04f,
                1.2f, 0.24f, C(0f, 0f, 0f, 0.28f), -60, soft: true);
            ShapeFactory.Triangle(t, "pot",
                new Vector2(x - 0.42f, FloorY + 0.72f),
                new Vector2(x + 0.42f, FloorY + 0.72f),
                new Vector2(x + 0.30f, FloorY + 0.05f),
                C(0.78f, 0.42f, 0.26f), -48);
            ShapeFactory.Triangle(t, "pot-2",
                new Vector2(x - 0.42f, FloorY + 0.72f),
                new Vector2(x + 0.30f, FloorY + 0.05f),
                new Vector2(x - 0.30f, FloorY + 0.05f),
                C(0.78f, 0.42f, 0.26f), -48);
            ShapeFactory.Quad(t, "pot-rim", x, FloorY + 0.76f, 0.95f, 0.16f,
                C(0.85f, 0.50f, 0.32f), -47);
            for (int i = 0; i < 7; i++)
            {
                float angle = -55f + i * 18f;
                float rad = angle * Mathf.Deg2Rad;
                float lx = x + Mathf.Sin(rad) * 0.75f;
                float ly = FloorY + 1.55f + Mathf.Cos(rad) * 0.45f;
                ShapeFactory.Ellipse(t, "leaf", lx, ly, 0.34f, 1.15f,
                    i % 2 == 0 ? C(0.24f, 0.62f, 0.34f)
                               : C(0.30f, 0.72f, 0.40f), -46)
                    .transform.localRotation =
                        Quaternion.Euler(0f, 0f, -angle);
            }
            // Hanging plant near the window.
            ShapeFactory.Quad(t, "hanging-string", -1.9f, 4.35f,
                0.04f, 1.1f, C(0.85f, 0.80f, 0.65f), -80);
            ShapeFactory.Ellipse(t, "hanging-pot", -1.9f, 3.72f,
                0.62f, 0.45f, C(0.70f, 0.38f, 0.24f), -79);
            for (int i = 0; i < 5; i++)
                ShapeFactory.Ellipse(t, "hanging-leaf",
                    -2.15f + i * 0.13f, 3.42f - (i % 3) * 0.16f,
                    0.20f, 0.55f, C(0.28f, 0.68f, 0.38f), -78);
        }

        private void BuildPictureAndClock(Transform t)
        {
            // Framed star picture (Lux's theme).
            ShapeFactory.Quad(t, "picture-frame", 0.6f, 3.15f, 1.7f, 1.35f,
                C(0.85f, 0.68f, 0.35f), -90);
            ShapeFactory.Quad(t, "picture", 0.6f, 3.15f, 1.45f, 1.10f,
                C(0.13f, 0.12f, 0.32f), -89);
            ShapeFactory.Ellipse(t, "picture-moon", 0.95f, 3.38f,
                0.42f, 0.42f, C(0.98f, 0.90f, 0.60f), -88);
            ShapeFactory.Ellipse(t, "picture-moon-cut", 1.08f, 3.45f,
                0.36f, 0.36f, C(0.13f, 0.12f, 0.32f), -87);
            var starPos = new[]
            {
                new Vector2(0.15f, 3.45f), new Vector2(0.45f, 3.05f),
                new Vector2(0.25f, 2.85f), new Vector2(0.85f, 2.92f)
            };
            foreach (Vector2 p in starPos)
                ShapeFactory.Ellipse(t, "picture-star", p.x, p.y,
                    0.13f, 0.13f, C(1f, 0.95f, 0.70f), -87);
            // Wall clock.
            ShapeFactory.Ellipse(t, "wall-clock", 5.1f, 3.55f, 0.95f, 0.95f,
                C(0.55f, 0.38f, 0.22f), -90);
            ShapeFactory.Ellipse(t, "wall-clock-face", 5.1f, 3.55f,
                0.80f, 0.80f, C(0.96f, 0.93f, 0.86f), -89);
            ShapeFactory.Quad(t, "wall-clock-hand", 5.1f, 3.68f,
                0.06f, 0.30f, C(0.20f, 0.16f, 0.30f), -88, -50f);
            ShapeFactory.Quad(t, "wall-clock-hand", 5.22f, 3.52f,
                0.06f, 0.24f, C(0.20f, 0.16f, 0.30f), -88, 95f);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_lampGlow != null)
            {
                float a = 0.26f + Mathf.Sin(_time * 1.7f) * 0.05f;
                _lampGlow.color = new Color(1f, 0.85f, 0.50f, a);
            }
        }
    }
}
