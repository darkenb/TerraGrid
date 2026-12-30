using System.Collections.Generic;

namespace BUG_TerraGrid
{
    public enum Language { English, Chinese, Turkish }

    // The mod's messages; the English text is the key. Item and recipe names are the game's.
    public static class Lang
    {
        public static Language Current = Language.English;

        // English -> { Chinese, Turkish }
        static readonly Dictionary<string, string[]> texts = new Dictionary<string, string[]>
        {
            ["Click the first corner"] = new[] { "点击第一个角", "İlk köşeye tıkla" },
            ["A Dark Fog base pit is in the selection; remove it with the normal foundation brush first."] = new[] { "选区内有黑雾基地坑洞；请先用普通地基笔刷清除。", "Seçimde Karanlık Sis üssü çukuru var; önce normal temel fırçasıyla kaldır." },
            ["Pick a foundation first."] = new[] { "请先选择地基。", "Önce bir temel seç." },
            ["Area painting cancelled."] = new[] { "区域铺设已取消。", "Alan döşeme iptal edildi." },
            ["Area painting stopped: you left the planet."] = new[] { "区域铺设已停止：你离开了星球。", "Alan döşeme durdu: gezegenden ayrıldın." },
            ["Area painting stopped; see the BepInEx log."] = new[] { "区域铺设已停止；请查看 BepInEx 日志。", "Alan döşeme durdu; BepInEx günlüğüne bak." },
            ["long way around"] = new[] { "绕行远路", "uzun yoldan" },
            ["Area painting on"] = new[] { "区域铺设已开启", "Alan döşeme açık" },
            ["Area painting off"] = new[] { "区域铺设已关闭", "Alan döşeme kapalı" },
            ["Short way between corners"] = new[] { "两角之间走近路", "Köşeler arasında kısa yol" },
            ["Long way around the planet"] = new[] { "绕星球走远路", "Gezegenin çevresinden uzun yol" },
            ["fixing locked levels"] = new[] { "修正锁定高度", "kilitli yükseklikler düzeltiliyor" },
            ["Locked terrain levels are lowered to the foundation"] = new[] { "锁定的地形高度会降到地基高度", "Kilitli arazi yükseklikleri temele indirilir" },
            ["Locked terrain levels are left as they are"] = new[] { "锁定的地形高度保持不变", "Kilitli arazi yükseklikleri olduğu gibi kalır" },
            ["Area painting paused"] = new[] { "区域铺设已暂停", "Alan döşeme duraklatıldı" },
            ["Area painting resumed"] = new[] { "区域铺设已继续", "Alan döşeme sürüyor" },
            ["Selected: {0} × {1} ({2} tiles)"] = new[] { "已选：{0} × {1}（{2} 格）", "Seçili: {0} × {1} ({2} karo)" },
            ["Painting: {0}/{1} ({2}%)"] = new[] { "铺设中：{0}/{1}（{2}%）", "Döşeniyor: {0}/{1} (%{2})" },
            ["(paused)"] = new[] { "（已暂停）", "(duraklatıldı)" },
            ["Area painting done: {0} tiles."] = new[] { "区域铺设完成：{0} 格。", "Alan döşeme bitti: {0} karo." },
            ["Out of range — painting continues when you get close to the blue squares."] = new[] { "超出范围 — 靠近蓝色方格后会继续铺设。", "Menzil dışında — mavi karelere yaklaşınca döşeme sürer." },
            ["Not enough foundation — need {0}, have {1}."] = new[] { "地基不足 — 需要 {0}，现有 {1}。", "Temel yetersiz — gereken {0}, eldeki {1}." },
            ["Not enough soil pile — need ≈{0}, have {1}."] = new[] { "沙土不足 — 需要约 {0}，现有 {1}。", "Toprak yetersiz — gereken ≈{0}, eldeki {1}." },
        };

        public static string T(string english)
        {
            int idx = (int)Current - 1;
            return idx >= 0 && texts.TryGetValue(english, out var t) && idx < t.Length ? t[idx] : english;
        }

        public static string F(string english, params object[] args) => string.Format(System.Globalization.CultureInfo.InvariantCulture, T(english), args);

        public static IEnumerable<KeyValuePair<string, string[]>> All => texts;
    }
}
