using System.Collections.Generic;
using UnityEngine;

namespace LifePet.UnityShell
{
    // Lux as a layered sprite rig, mirroring the Godot shell: painted
    // layers cut from the approved sheet, each rotating around its real
    // pivot (rig.json), animated procedurally - breathing, lantern and
    // hat pendulum lag, opposite arm swing while walking, blink,
    // magic sparkles. State frames (work/sleep/happy/...) swap in for
    // special conditions; idle/walk are always rig-animated, never a
    // sliding static photo. The back sprite shows when leaving
    // through the door.
    public sealed class LuxPet : MonoBehaviour
    {
        private sealed class Layer
        {
            public string Name;
            public Transform Node;
            public SpriteRenderer Renderer;
            public Vector2 PivotPx;
            public int Order;
        }

        // name, file, pivot (canvas px, top-left origin), sorting order.
        // Pivots copied from assets/characters/lux/rig.json.
        private static readonly object[,] LayerDefs =
        {
            { "lantern-left",  "rig/lantern-left.png",  142f, 148f, 10 },
            { "lantern-right", "rig/lantern-right.png", 366f, 182f, 10 },
            { "feet-hem",      "rig/feet-hem.png",      256f, 468f, 20 },
            { "body",          "rig/body.png",          256f, 492f, 30 },
            { "arm-left",      "rig/arm-left.png",      208f, 272f, 40 },
            { "arm-right",     "rig/arm-right.png",     318f, 272f, 40 },
            { "head",          "rig/head.png",          256f, 228f, 50 },
            { "hat",           "rig/hat.png",           256f, 142f, 60 },
            { "sparkles",      "rig/sparkles.png",      256f, 256f, 70 },
        };

        private readonly Dictionary<string, Layer> _layers =
            new Dictionary<string, Layer>();
        private SpriteRenderer _frameRenderer; // state frame / back view
        private Transform _rigRoot;
        private Transform _eyelidL, _eyelidR;

        private float _time;
        private float _lanternVelL, _lanternVelR, _hatVel, _hemVel;
        private float _lanternAngL, _lanternAngR, _hatAng, _hemAng;
        private float _sparkleUntil;
        private float _nextBlink;
        private float _blinkUntil;
        private Vector3 _prevPos;

        public bool Walking { get; set; }
        public bool Working { get; set; }
        public bool Sleeping { get; set; }
        public bool FacingLeft { get; set; }
        public string StateFrame { get; private set; } // null = rig

        public void Build()
        {
            _rigRoot = new GameObject("LuxRig").transform;
            _rigRoot.SetParent(transform, false);

            for (int i = 0; i < LayerDefs.GetLength(0); i++)
            {
                string name = (string)LayerDefs[i, 0];
                string file = (string)LayerDefs[i, 1];
                var pivot = new Vector2((float)LayerDefs[i, 2],
                                        (float)LayerDefs[i, 3]);
                int order = (int)LayerDefs[i, 4];

                var go = new GameObject(name);
                go.transform.SetParent(_rigRoot, false);
                // Layer origin sits at its pivot, relative to the feet
                // center (256,492) which is this pet's origin.
                go.transform.localPosition = new Vector3(
                    (pivot.x - 256f) / SpriteLoader.PixelsPerUnit,
                    (SpriteLoader.Baseline - pivot.y) / SpriteLoader.PixelsPerUnit,
                    0f);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = SpriteLoader.Load(file, pivot);
                renderer.sortingOrder = order;
                _layers[name] = new Layer
                {
                    Name = name, Node = go.transform,
                    Renderer = renderer, PivotPx = pivot, Order = order
                };
            }

            // Soft eyelids for blinking (dark ellipses over the eyes).
            _eyelidL = MakeEyelid("eyelid-left", 222f, 205f);
            _eyelidR = MakeEyelid("eyelid-right", 290f, 205f);

            var frameGo = new GameObject("StateFrame");
            frameGo.transform.SetParent(transform, false);
            _frameRenderer = frameGo.AddComponent<SpriteRenderer>();
            _frameRenderer.sortingOrder = 45;
            _frameRenderer.enabled = false;

            _nextBlink = Time.time + Random.Range(2f, 5f);
            _prevPos = transform.position;
        }

        private Transform MakeEyelid(string name, float px, float py)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_rigRoot, false);
            go.transform.localPosition = new Vector3(
                (px - 256f) / SpriteLoader.PixelsPerUnit,
                (SpriteLoader.Baseline - py) / SpriteLoader.PixelsPerUnit, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = ShapeFactory.EllipseSprite();
            renderer.color = new Color(0.13f, 0.10f, 0.20f, 0.92f);
            renderer.sortingOrder = 55;
            go.transform.localScale = new Vector3(0.34f, 0.02f, 1f);
            return go.transform;
        }

        // null returns to the animated rig; otherwise a state frame
        // file name under StreamingAssets/lux ("work.png", "back.png"...).
        public void SetStateFrame(string file)
        {
            StateFrame = file;
            if (file == null)
            {
                _frameRenderer.enabled = false;
                _rigRoot.gameObject.SetActive(true);
                return;
            }
            Sprite sprite = SpriteLoader.LoadFrame(file);
            if (sprite == null) { SetStateFrame(null); return; }
            _frameRenderer.sprite = sprite;
            _frameRenderer.enabled = true;
            _rigRoot.gameObject.SetActive(false);
        }

        public void Sparkle(float seconds = 1.6f)
        {
            _sparkleUntil = Time.time + seconds;
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            _time += dt;

            // Horizontal velocity drives pendulum lag, like the Godot rig.
            float vx = dt > 0f
                ? (transform.position.x - _prevPos.x) / dt : 0f;
            _prevPos = transform.position;
            float drive = Mathf.Clamp(-vx * 14f, -26f, 26f);

            _lanternAngL = Spring(_lanternAngL, ref _lanternVelL, drive, 42f, 5.5f, dt);
            _lanternAngR = Spring(_lanternAngR, ref _lanternVelR, drive * 0.85f, 38f, 5.0f, dt);
            _hatAng = Spring(_hatAng, ref _hatVel, drive * 0.55f, 30f, 4.5f, dt);
            _hemAng = Spring(_hemAng, ref _hemVel, drive * 0.7f, 34f, 5.0f, dt);

            float breathe = Sleeping
                ? Mathf.Sin(_time * 1.1f) * 0.018f
                : Mathf.Sin(_time * 1.9f) * 0.012f;
            float walkPhase = _time * 7.5f;
            float bob = Walking ? Mathf.Abs(Mathf.Sin(walkPhase)) * 0.09f : 0f;
            float armSwing = Walking ? Mathf.Sin(walkPhase) * 22f : Mathf.Sin(_time * 1.9f) * 3f;
            float typing = Working && !Walking
                ? Mathf.Sin(_time * 16f) * 5f : 0f;

            _rigRoot.localPosition = new Vector3(0f, bob, 0f);
            _rigRoot.localScale = new Vector3(
                (FacingLeft ? -1f : 1f) * (1f - breathe * 0.5f),
                1f + breathe, 1f);
            _frameRenderer.transform.localPosition = new Vector3(0f, bob, 0f);
            _frameRenderer.transform.localScale =
                new Vector3(FacingLeft ? -1f : 1f, 1f + breathe, 1f);

            SetLayerAngle("body", Walking ? Mathf.Sin(walkPhase) * 2.2f : 0f);
            SetLayerAngle("feet-hem", _hemAng + (Walking ? Mathf.Sin(walkPhase) * 3f : 0f));
            SetLayerAngle("head", Mathf.Sin(_time * 0.9f) * 2.5f +
                                  (Sleeping ? 7f : 0f));
            SetLayerAngle("hat", _hatAng + (Sleeping ? 9f : 0f));
            SetLayerAngle("arm-left", armSwing + typing);
            SetLayerAngle("arm-right", -armSwing - typing);
            SetLayerAngle("lantern-left",
                _lanternAngL + Mathf.Sin(_time * 1.6f) * 4f);
            SetLayerAngle("lantern-right",
                _lanternAngR + Mathf.Sin(_time * 1.6f + 1.3f) * 4f);

            // Lantern glow pulse while working; sparkles on demand.
            float glow = Working ? 0.85f + Mathf.Sin(_time * 5f) * 0.15f : 1f;
            SetLayerTint("lantern-left", new Color(glow, glow, 0.92f + glow * 0.08f));
            SetLayerTint("lantern-right", new Color(glow, glow, 0.92f + glow * 0.08f));

            Layer sparkles;
            if (_layers.TryGetValue("sparkles", out sparkles))
            {
                bool show = Time.time < _sparkleUntil;
                sparkles.Renderer.enabled = show;
                if (show)
                {
                    float s = 1f + Mathf.Sin(_time * 9f) * 0.06f;
                    sparkles.Node.localScale = new Vector3(s, s, 1f);
                    sparkles.Node.localRotation =
                        Quaternion.Euler(0f, 0f, Mathf.Sin(_time * 3f) * 5f);
                }
            }

            // Blink: eyelids close briefly every few seconds.
            if (Time.time >= _nextBlink && !Sleeping)
            {
                _blinkUntil = Time.time + 0.13f;
                _nextBlink = Time.time + Random.Range(2.2f, 5.5f);
            }
            float lid = (Sleeping || Time.time < _blinkUntil) ? 0.30f : 0.02f;
            if (_eyelidL != null)
            {
                _eyelidL.localScale = new Vector3(0.34f, lid, 1f);
                _eyelidR.localScale = new Vector3(0.34f, lid, 1f);
            }
        }

        private static float Spring(float angle, ref float velocity,
            float target, float stiffness, float damping, float dt)
        {
            float force = (target - angle) * stiffness - velocity * damping;
            velocity += force * dt;
            return angle + velocity * dt;
        }

        private void SetLayerAngle(string name, float degrees)
        {
            Layer layer;
            if (_layers.TryGetValue(name, out layer))
                layer.Node.localRotation = Quaternion.Euler(0f, 0f, degrees);
        }

        private void SetLayerTint(string name, Color color)
        {
            Layer layer;
            if (_layers.TryGetValue(name, out layer))
                layer.Renderer.color = color;
        }
    }
}
