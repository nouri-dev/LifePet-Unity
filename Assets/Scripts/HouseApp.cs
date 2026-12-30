using UnityEngine;

namespace LifePet.UnityShell
{
    // House shell logic: polls state.json every second, shows stats
    // and status, sends whistle_home / send_outside intents and
    // animates the brain's decision (door entry/exit). It never
    // computes pet rules - identical contract to the Godot shell.
    // UI is IMGUI on purpose: no Canvas/prefab/font assets to wire,
    // so first Play works with zero manual setup.
    public sealed class HouseApp : MonoBehaviour
    {
        private StateStore _store;
        private LuxPet _pet;
        private string _language = "fa";
        private string _message = "";
        private float _messageUntil;
        private float _nextPoll;
        private string _pendingIntentId = "";
        private string _lastShownResultId = "";
        private string _knownLocation = "";

        // Door walk animation state.
        private bool _walking;
        private float _walkFromX, _walkToX, _walkT, _walkDuration;
        private bool _hideAfterWalk;
        private bool _backViewWalk;

        private GUIStyle _titleStyle, _labelStyle, _buttonStyle, _barLabelStyle;
        private Font _uiFont;

        public void Init(StateStore store, LuxPet pet)
        {
            _store = store;
            _pet = pet;
            _language = store.Language;
            _knownLocation = store.Location;
            ApplyLocationVisuals(instant: true);
            if (!store.Loaded)
                ShowMessage(I18n.T(_language, "game.noState"), 8f);
        }

        private void Update()
        {
            if (Time.time >= _nextPoll)
            {
                _nextPoll = Time.time + 1f;
                Poll();
            }
            UpdateWalk();
        }

        private void Poll()
        {
            _store.Reload();
            _language = _store.Language;

            IntentResultData result = _store.Data.LastIntentResult;
            if (result != null && !string.IsNullOrEmpty(result.IntentId) &&
                result.IntentId != _lastShownResultId)
            {
                _lastShownResultId = result.IntentId;
                if (result.IntentId == _pendingIntentId)
                    _pendingIntentId = "";
                HandleResult(result);
            }

            string location = _store.Location;
            if (location != _knownLocation && !_walking)
            {
                _knownLocation = location;
                ApplyLocationVisuals(instant: false);
            }
            ApplyConditionFrame();
        }

        private void HandleResult(IntentResultData result)
        {
            string text = I18n.T(_language, result.ReasonKey);
            ShowMessage(text, 5f);
            _knownLocation = result.Location;
            if (result.Accepted && result.Type == "whistle_home")
            {
                // Enter through the door, front rig, sparkles.
                _pet.gameObject.SetActive(true);
                _pet.SetStateFrame(null);
                _pet.Sparkle(2f);
                StartWalk(HouseBuilder.DoorX, HouseBuilder.HomeX,
                          hideAfter: false, backView: false);
            }
            else if (result.Accepted && result.Type == "send_outside")
            {
                // Leave through the door showing the back sprite.
                _pet.gameObject.SetActive(true);
                StartWalk(_pet.transform.position.x, HouseBuilder.DoorX,
                          hideAfter: true, backView: true);
            }
            else
            {
                ApplyLocationVisuals(instant: false);
            }
        }

        private void ApplyLocationVisuals(bool instant)
        {
            string location = _store.Location;
            if (location == "Home")
            {
                _pet.gameObject.SetActive(true);
                if (instant)
                    _pet.transform.position = new Vector3(
                        HouseBuilder.HomeX, HouseBuilder.FloorY, 0f);
            }
            else
            {
                // Outside on the desktop or asleep on an app: empty house.
                if (!_walking) _pet.gameObject.SetActive(false);
            }
        }

        // Special-condition state frames, same mapping idea as Godot:
        // dead/sick/critical/hungry/sleeping swap the painted frame,
        // otherwise the animated rig. Display only, no rules.
        private void ApplyConditionFrame()
        {
            if (_walking || !_pet.gameObject.activeSelf) return;
            PetStateData s = _store.Data.State;
            string frame = null;
            if (s.IsDead || s.Health <= 0) frame = "dead.png";
            else if (s.Health < 25) frame = "critical.png";
            else if (s.Health < 45) frame = "sick.png";
            else if (s.Hunger >= 85) frame = "hungry.png";
            else if (s.Energy < 20) frame = "sleep.png";
            _pet.Sleeping = frame == "sleep.png";
            if (_pet.StateFrame != frame) _pet.SetStateFrame(frame);
        }

        private void StartWalk(float fromX, float toX, bool hideAfter,
                               bool backView)
        {
            _walking = true;
            _walkFromX = fromX;
            _walkToX = toX;
            _walkT = 0f;
            _walkDuration = Mathf.Max(0.6f, Mathf.Abs(toX - fromX) / 2.6f);
            _hideAfterWalk = hideAfter;
            _backViewWalk = backView;
            _pet.Walking = true;
            _pet.FacingLeft = toX < fromX;
            if (backView) _pet.SetStateFrame("back.png");
            else _pet.SetStateFrame(null);
            Vector3 p = _pet.transform.position;
            _pet.transform.position = new Vector3(fromX, HouseBuilder.FloorY, p.z);
        }

        private void UpdateWalk()
        {
            if (!_walking) return;
            _walkT += Time.deltaTime / _walkDuration;
            float t = Mathf.Clamp01(_walkT);
            float eased = t * t * (3f - 2f * t); // smoothstep
            float x = Mathf.Lerp(_walkFromX, _walkToX, eased);
            _pet.transform.position = new Vector3(
                x, HouseBuilder.FloorY, _pet.transform.position.z);
            if (t >= 1f)
            {
                _walking = false;
                _pet.Walking = false;
                if (_hideAfterWalk)
                {
                    _pet.gameObject.SetActive(false);
                    _pet.SetStateFrame(null);
                }
                else
                {
                    _pet.Sparkle(1.4f);
                }
                _knownLocation = _store.Location;
            }
        }

        private void ShowMessage(string text, float seconds)
        {
            _message = text;
            _messageUntil = Time.time + seconds;
        }

        private void SendIntent(string type)
        {
            string id = _store.AppendIntent(type);
            if (string.IsNullOrEmpty(id)) return;
            _pendingIntentId = id;
            ShowMessage(I18n.T(_language, "game.intentWaiting"), 6f);
        }

        // ------------------------------------------------------------ UI

        private void EnsureStyles()
        {
            if (_titleStyle != null) return;
            // Tahoma/Segoe UI carry Persian glyphs on Windows; Unity's
            // legacy text still does not shape Arabic script (letters
            // may appear disconnected) - a known comparison point
            // against Godot, noted in the README.
            _uiFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Tahoma", "Segoe UI", "Arial" }, 16);
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont, fontSize = 26, fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont, fontSize = 17,
                normal = { textColor = Color.white }
            };
            _barLabelStyle = new GUIStyle(GUI.skin.label)
            {
                font = _uiFont, fontSize = 14,
                normal = { textColor = Color.white }
            };
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                font = _uiFont, fontSize = 17,
                padding = new RectOffset(14, 14, 9, 9)
            };
        }

        private void OnGUI()
        {
            EnsureStyles();
            PetStateData s = _store.Data.State;
            string name = string.IsNullOrEmpty(s.Name) ? "Lux" : s.Name;

            // Top bar.
            GUI.Box(new Rect(0, 0, Screen.width, 64), "");
            GUI.Label(new Rect(18, 12, 520, 40),
                I18n.T(_language, "game.title", "name", name) +
                "   ·   " + I18n.T(_language, "game.unityShell"),
                _titleStyle);
            if (GUI.Button(new Rect(Screen.width - 150, 12, 132, 40),
                    I18n.T(_language, "game.language"), _buttonStyle))
            {
                string next = _language == "fa" ? "en" : "fa";
                if (_store.SetLanguage(next)) _language = next;
                else _language = next; // shell-local until state exists
            }

            // Status + message.
            string statusKey = _store.Location == "Home" ? "game.atHome"
                : _store.Location == "SleepingOnApp" ? "game.sleepingOnApp"
                : "game.outside";
            GUI.Label(new Rect(18, 74, 700, 30),
                I18n.T(_language, statusKey) + "   ·   " +
                I18n.T(_language, "game.level", "level",
                       s.Level.ToString()),
                _labelStyle);
            if (!_pet.gameObject.activeSelf && !_walking)
                GUI.Label(new Rect(Screen.width / 2f - 260, Screen.height * 0.42f,
                                   520, 36),
                    I18n.T(_language, "game.emptyNote"), _titleStyle);
            if (Time.time < _messageUntil && !string.IsNullOrEmpty(_message))
                GUI.Box(new Rect(Screen.width / 2f - 330, 112, 660, 44),
                        _message, _labelStyle);

            // Stats panel.
            float panelX = 18, panelY = Screen.height - 196;
            GUI.Box(new Rect(panelX - 8, panelY - 10, 356, 186), "");
            DrawBar(panelX, panelY, "game.statsHealth", s.Health,
                    new Color(0.35f, 0.85f, 0.45f));
            DrawBar(panelX, panelY + 42, "game.statsHunger", s.Hunger,
                    new Color(0.95f, 0.65f, 0.25f));
            DrawBar(panelX, panelY + 84, "game.statsHappiness", s.Happiness,
                    new Color(0.95f, 0.50f, 0.70f));
            DrawBar(panelX, panelY + 126, "game.statsEnergy", s.Energy,
                    new Color(0.35f, 0.70f, 0.95f));

            // Actions.
            float btnY = Screen.height - 76;
            if (GUI.Button(new Rect(Screen.width - 560, btnY, 262, 54),
                    I18n.T(_language, "game.whistle"), _buttonStyle))
                SendIntent("whistle_home");
            if (GUI.Button(new Rect(Screen.width - 282, btnY, 262, 54),
                    I18n.T(_language, "game.goOutside"), _buttonStyle))
                SendIntent("send_outside");
        }

        private void DrawBar(float x, float y, string labelKey,
                             double value, Color color)
        {
            GUI.Label(new Rect(x, y, 110, 24),
                I18n.T(_language, labelKey), _barLabelStyle);
            float barX = x + 116;
            GUI.Box(new Rect(barX, y + 3, 170, 16), "");
            Color prev = GUI.color;
            GUI.color = color;
            float fill = Mathf.Clamp01((float)(value / 100.0)) * 166f;
            GUI.DrawTexture(new Rect(barX + 2, y + 5, fill, 12),
                            Texture2D.whiteTexture);
            GUI.color = prev;
            GUI.Label(new Rect(barX + 178, y, 50, 24),
                Mathf.RoundToInt((float)value).ToString(), _barLabelStyle);
        }
    }
}
