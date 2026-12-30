using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace LifePet.UnityShell
{
    // Shared state contract with the WPF desktop shell (the brain).
    // Same files as the Godot shell:
    //   %APPDATA%/LifePet/state.json     (owned by LifePet.Core)
    //   %APPDATA%/LifePet/intents.jsonl  (append-only intents from shells)
    // Override for tests/dev: environment variable LIFEPET_STATE.
    // ONE CENTRAL BRAIN: this shell never computes pet rules. It only
    // appends intents (whistle_home / send_outside / select_character);
    // LifePet.Core applies the rules exactly once per intent id and
    // writes LastIntentResult back into state.json for display here.
    // Contract: docs/api-contracts-fa.md in the Godot repository.
    // The only field this shell writes directly is Settings.Language,
    // preserving everything else byte for byte.

    [Serializable]
    public sealed class PetStateData
    {
        public string Name = "";
        public string CharacterId = "pixel";
        public double Health = 80;
        public double Hunger = 30;
        public double Happiness = 70;
        public double Energy = 80;
        public int Level = 1;
        public string Location = "OutsideDesktop"; // Home | OutsideDesktop | SleepingOnApp
        public bool IsDead;
    }

    [Serializable]
    public sealed class SettingsData
    {
        public string Language = "fa";
    }

    [Serializable]
    public sealed class IntentResultData
    {
        public string IntentId = "";
        public string Type = "";
        public bool Accepted;
        public string ReasonKey = "";
        public string Location = "";
        public string CharacterId = "";
    }

    [Serializable]
    public sealed class PersistedData
    {
        public PetStateData State = new PetStateData();
        public SettingsData Settings = new SettingsData();
        public IntentResultData LastIntentResult;
    }

    public sealed class StateStore
    {
        public string StatePath { get; private set; }
        public PersistedData Data { get; private set; }
        public bool Loaded { get; private set; }

        private int _intentCounter;

        public StateStore()
        {
            StatePath = ResolvePath();
            Reload();
        }

        private static string ResolvePath()
        {
            string overridePath = Environment.GetEnvironmentVariable("LIFEPET_STATE");
            if (!string.IsNullOrEmpty(overridePath)) return overridePath;
            string appData = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);
            if (!string.IsNullOrEmpty(appData))
                return Path.Combine(appData, "LifePet", "state.json");
            return Path.Combine(Application.persistentDataPath, "lifepet-state.json");
        }

        public string IntentsPath
        {
            get
            {
                string dir = Path.GetDirectoryName(StatePath);
                return Path.Combine(dir ?? "", "intents.jsonl");
            }
        }

        public bool Reload()
        {
            Loaded = false;
            try
            {
                if (!File.Exists(StatePath)) { Data = new PersistedData(); return false; }
                string text = File.ReadAllText(StatePath);
                PersistedData parsed = JsonUtility.FromJson<PersistedData>(text);
                if (parsed == null) { Data = new PersistedData(); return false; }
                if (parsed.State == null) parsed.State = new PetStateData();
                if (parsed.Settings == null) parsed.Settings = new SettingsData();
                Data = parsed;
                Loaded = true;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("LifePet: could not read state.json: " + e.Message);
                Data = new PersistedData();
                return false;
            }
        }

        public string Location { get { return Data.State.Location ?? "OutsideDesktop"; } }
        public string CharacterId { get { return Data.State.CharacterId ?? "pixel"; } }
        public string Language
        {
            get
            {
                string lang = Data.Settings.Language;
                return string.IsNullOrEmpty(lang) ? "fa" : lang;
            }
        }

        // Writes only Settings.Language into the existing file, preserving
        // every other field exactly (fresh read first, write-then-replace),
        // so a fresh brain result is never clobbered.
        public bool SetLanguage(string code)
        {
            try
            {
                if (!File.Exists(StatePath)) return false;
                string text = File.ReadAllText(StatePath);
                string updated = new Regex("(\"Language\"\\s*:\\s*\")[^\"]*(\")")
                    .Replace(text, "${1}" + code + "${2}", 1);
                if (updated == text) return false;
                string tmp = StatePath + ".tmp";
                File.WriteAllText(tmp, updated);
                if (File.Exists(StatePath)) File.Delete(StatePath);
                File.Move(tmp, StatePath);
                Data.Settings.Language = code;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("LifePet: could not save language: " + e.Message);
                return false;
            }
        }

        // Appends one intent line and returns its unique id ("" on failure).
        // No rule computation here: whether the pet comes home is decided
        // by LifePet.Core alone. If the desktop app is not running, the
        // intent stays in the file and is answered on its next run.
        public string AppendIntent(string type, string characterId = null)
        {
            try
            {
                string dir = Path.GetDirectoryName(StatePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                _intentCounter++;
                long ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                string id = ms + "-" + _intentCounter + "-" +
                            Guid.NewGuid().ToString("N").Substring(0, 8);
                string timestamp = DateTimeOffset.Now.ToString("o");
                string line = "{\"schemaVersion\":1,\"id\":\"" + id +
                              "\",\"type\":\"" + type + "\"";
                if (!string.IsNullOrEmpty(characterId))
                    line += ",\"characterId\":\"" + characterId + "\"";
                line += ",\"timestamp\":\"" + timestamp + "\"}\n";
                File.AppendAllText(IntentsPath, line);
                return id;
            }
            catch (Exception e)
            {
                Debug.LogWarning("LifePet: could not append intent: " + e.Message);
                return "";
            }
        }
    }
}
