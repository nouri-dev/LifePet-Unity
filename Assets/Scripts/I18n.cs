using System.Collections.Generic;

namespace LifePet.UnityShell
{
    // Fa/En strings for the game shell, same keys as the Godot shell
    // (apps/game-godot/i18n). ReasonKey values written by the brain into
    // LastIntentResult are looked up here; unknown keys show as-is.
    public static class I18n
    {
        private static readonly Dictionary<string, string> Fa =
            new Dictionary<string, string>
        {
            { "game.title", "خونهٔ {name}" },
            { "game.whistle", "سوت بزن، بیاد خونه" },
            { "game.goOutside", "بفرستش بیرون روی دسکتاپ" },
            { "game.language", "English" },
            { "game.emptyNote", "رفته بیرون… روی دسکتاپه" },
            { "game.atHome", "توی خونه‌ست" },
            { "game.outside", "بیرونه، روی دسکتاپ" },
            { "game.sleepingOnApp", "روی یه برنامه خوابیده و قفلش کرده" },
            { "game.whistle.comesHome", "اومدم خونه!" },
            { "game.whistle.alreadyHome", "من که توی خونه‌ام!" },
            { "game.whistle.refusesMood", "نه، قهرم… اول بهم غذا بده یا یه کار واقعی بکن." },
            { "game.whistle.refusesTired", "خیلی خسته‌ام، الان نمی‌تونم بیام خونه…" },
            { "game.whistle.dead", "…" },
            { "game.wentOutside", "رفتم بیرون روی دسکتاپ!" },
            { "game.noState", "فایل وضعیت پیدا نشد؛ اول برنامهٔ دسکتاپ رو اجرا کن." },
            { "game.intentWaiting", "سوت رو فرستادم… منتظر جوابشم (برنامهٔ دسکتاپ باید روشن باشه)" },
            { "game.character.selected", "کاراکتر عوض شد!" },
            { "game.character.unknown", "این کاراکتر رو نمی‌شناسم." },
            { "game.statsHealth", "سلامتی" },
            { "game.statsHunger", "گرسنگی" },
            { "game.statsHappiness", "خوشحالی" },
            { "game.statsEnergy", "انرژی" },
            { "game.level", "لول {level}" },
            { "game.unityShell", "پوستهٔ آزمایشی Unity" },
        };

        private static readonly Dictionary<string, string> En =
            new Dictionary<string, string>
        {
            { "game.title", "{name}'s House" },
            { "game.whistle", "Whistle it home" },
            { "game.goOutside", "Send it outside to the desktop" },
            { "game.language", "فارسی" },
            { "game.emptyNote", "Went outside… on the desktop" },
            { "game.atHome", "At home" },
            { "game.outside", "Outside, on the desktop" },
            { "game.sleepingOnApp", "Asleep on an app, locking it" },
            { "game.whistle.comesHome", "Coming home!" },
            { "game.whistle.alreadyHome", "I'm already home!" },
            { "game.whistle.refusesMood", "No, I'm sulking… feed me or do some real activity first." },
            { "game.whistle.refusesTired", "I'm too tired to walk home right now…" },
            { "game.whistle.dead", "…" },
            { "game.wentOutside", "Off to the desktop!" },
            { "game.noState", "No state file found; run the desktop app first." },
            { "game.intentWaiting", "Whistle sent… waiting for the answer (the desktop app must be running)" },
            { "game.character.selected", "Character changed!" },
            { "game.character.unknown", "I don't know that character." },
            { "game.statsHealth", "Health" },
            { "game.statsHunger", "Hunger" },
            { "game.statsHappiness", "Happiness" },
            { "game.statsEnergy", "Energy" },
            { "game.level", "Level {level}" },
            { "game.unityShell", "Unity experiment shell" },
        };

        public static string T(string language, string key)
        {
            Dictionary<string, string> table = language == "en" ? En : Fa;
            string value;
            if (table.TryGetValue(key, out value)) return value;
            if (En.TryGetValue(key, out value)) return value;
            return key;
        }

        public static string T(string language, string key, string placeholder, string replacement)
        {
            return T(language, key).Replace("{" + placeholder + "}", replacement);
        }
    }
}
