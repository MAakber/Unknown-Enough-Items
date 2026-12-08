using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

internal static class I18nTests
{
    internal static void Run(Action<bool, string> check)
    {
        string originalMode = UeiPlugin.LanguageMode.Value;
        string originalLocale = Locale.currentLangName;
        SystemLanguage originalSystem = Application.systemLanguage;
        var originalPrefs = PlayerPrefs.Values.ToArray();
        try
        {
            AliasesAndCycle(check);
            AutomaticLanguage(check);
            TranslationTables(check);
            NativeTranslations(check);
        }
        finally
        {
            UeiPlugin.LanguageMode.Value = originalMode;
            Locale.currentLangName = originalLocale;
            Application.systemLanguage = originalSystem;
            PlayerPrefs.Values.Clear();
            foreach (var pair in originalPrefs) PlayerPrefs.Values.Add(pair.Key, pair.Value);
        }
        Console.WriteLine("PASS: complete EN/简体/繁體 tables, format arguments, language aliases/cycle, game/preference/system precedence and native translation preservation");
    }

    private static void AliasesAndCycle(Action<bool, string> check)
    {
        Locale.currentLangName = "en";
        Application.systemLanguage = SystemLanguage.English;
        string[][] aliases =
        [
            ["zh", "cn", "chs", "zh-CN", "zh_CN", "zh-Hans", "zh-Hans-TW", "zh-SG", "zh-MY",
                "zh-chs", "schinese", "Chinese", "ChineseSimplified", "Simplified Chinese", "Chinese (Simplified)", "简体中文", "簡體中文", "中文"],
            ["zh-Hant", "zh-hant-TW", "zh-Hant-CN", "zh-TW", "zh_TW", "zh-HK", "zh_MO", "cht", "zh-cht",
                "tchinese", "ChineseTraditional", "Traditional Chinese", "Chinese (Traditional)", "繁體中文", "繁体中文", "正體中文"],
            ["en", "eng", "English", "en-US", "en_GB"],
        ];
        string[] modes = ["zh", "zh-Hant", "en"];
        string[] expectedHeadings = ["获取途径", "取得途徑", "Acquisition"];
        for (int i = 0; i < aliases.Length; i++)
        foreach (string alias in aliases[i])
        {
            string padded = "  " + alias + "  ";
            UeiPlugin.LanguageMode.Value = padded;
            check(UeiI18n.NormalizeLanguageMode(padded) == modes[i], "Language alias did not normalize: " + alias);
            check(UeiI18n.ResolvedLanguageMode == modes[i] && UeiI18n.T("detail.acquisition") == expectedHeadings[i],
                "Explicit language must override game/system: " + alias);
            check(UeiI18n.IsChinese() == (i != 2), "Chinese detection lost an explicit script: " + alias);
        }

        string mode = "auto";
        foreach (string expected in new[] { "zh", "zh-Hant", "en", "auto" })
        {
            mode = UeiI18n.NextLanguageMode(mode);
            check(mode == expected, "The settings language cycle must include both Chinese scripts");
        }
        check(UeiI18n.NextLanguageMode("CHINESE") == "zh-Hant", "Legacy Chinese config must cycle to Traditional Chinese");
        check(UeiI18n.NextLanguageMode("zh_TW") == "en", "Traditional aliases must cycle from their displayed choice");
        check(UeiI18n.NextLanguageMode("ENG") == "auto", "Legacy English config must cycle to auto");
        foreach (string unknown in new[] { "", "auto", "unknown", "zh-hantish", "zh-hansard" })
            check(UeiI18n.NormalizeLanguageMode(unknown) == "auto", "Unrecognized modes must use auto: " + unknown);
    }

    private static void AutomaticLanguage(Action<bool, string> check)
    {
        UeiPlugin.LanguageMode.Value = "auto";
        Application.systemLanguage = SystemLanguage.English;
        PlayerPrefs.Values["locale"] = "zh-CN";
        foreach (string locale in new[] { "zh-TW", "zh_HK", "zh-Hant-MO", "Chinese (Traditional)", "繁體中文", "繁体中文" })
        {
            Locale.currentLangName = locale;
            check(UeiI18n.ResolvedLanguageMode == "zh-Hant" && UeiI18n.T("search.placeholder") == "搜尋...",
                "Auto must recognize Traditional game language before saved/system language: " + locale);
        }
        Application.systemLanguage = SystemLanguage.ChineseTraditional;
        Locale.currentLangName = "zh-CN";
        check(UeiI18n.T("search.placeholder") == "搜索...", "Explicit Simplified game locale must override a Traditional system");
        Locale.currentLangName = "en-US";
        check(UeiI18n.T("search.placeholder") == "Search...", "Explicit English game locale must override a Chinese system");
        Locale.currentLangName = "zh-Hans-TW";
        check(UeiI18n.ResolvedLanguageMode == "zh", "Explicit Hans script must take precedence over TW region");
        Locale.currentLangName = "zh-Hant-CN";
        check(UeiI18n.ResolvedLanguageMode == "zh-Hant", "Explicit Hant script must take precedence over CN region");

        Locale.currentLangName = "";
        Application.systemLanguage = SystemLanguage.English;
        PlayerPrefs.Values["locale"] = "zh_TW";
        check(UeiI18n.ResolvedLanguageMode == "zh-Hant", "A missing live locale must use the saved Traditional locale");
        PlayerPrefs.Values["locale"] = "en";
        Application.systemLanguage = SystemLanguage.ChineseTraditional;
        check(UeiI18n.ResolvedLanguageMode == "en", "Saved English locale must take precedence over system language");
        PlayerPrefs.Values.Clear();
        foreach (var test in new[]
        {
            (SystemLanguage.ChineseTraditional, "zh-Hant"),
            (SystemLanguage.ChineseSimplified, "zh"),
            (SystemLanguage.Chinese, "zh"),
            (SystemLanguage.English, "en"),
        })
        {
            Application.systemLanguage = test.Item1;
            check(UeiI18n.ResolvedLanguageMode == test.Item2, "Missing locale must fall back to the correct system script");
            Locale.currentLangName = "unrecognized language";
            check(UeiI18n.ResolvedLanguageMode == test.Item2, "Unrecognized locale must fall back to system language");
            Locale.currentLangName = "";
        }
        UeiPlugin.LanguageMode.Value = "unknown";
        Locale.currentLangName = "zh-TW";
        check(UeiI18n.ResolvedLanguageMode == "zh-Hant", "Invalid config must retain the existing automatic fallback");
    }

    private static void TranslationTables(Action<bool, string> check)
    {
        Dictionary<string, string> Table(string name) => (Dictionary<string, string>)typeof(UeiI18n)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var english = Table("En");
        object[] formatArgs = Enumerable.Range(0, 10).Select(i => (object)("argument" + i)).ToArray();
        foreach (var table in new[] { ("zh", Table("Zh")), ("zh-Hant", Table("ZhHant")) })
        {
            check(english.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(table.Item2.Keys),
                "Every UI language must have exactly the English key set: " + table.Item1);
            UeiPlugin.LanguageMode.Value = table.Item1;
            foreach (var pair in english)
            {
                string translated = UeiI18n.T(pair.Key);
                check(!string.IsNullOrWhiteSpace(translated) && translated == table.Item2[pair.Key],
                    "A localized key silently fell back or was empty: " + table.Item1 + "/" + pair.Key);
                string Placeholders(string value) => string.Join(",", Regex.Matches(value, @"\{(\d+)\}")
                    .Select(match => match.Groups[1].Value).OrderBy(index => index, StringComparer.Ordinal));
                check(Placeholders(translated) == Placeholders(pair.Value), "Format arguments changed: " + table.Item1 + "/" + pair.Key);
                _ = UeiI18n.Format(pair.Key, formatArgs);
            }
            check(UeiI18n.T("nonexistent.key") == "nonexistent.key", "Unknown keys must remain readable");
            check(UeiI18n.T("settings.language.zh") == "简体中文"
                && UeiI18n.T("settings.language.zh-Hant") == "繁體中文", "Both Chinese scripts need unambiguous settings labels");
        }
        UeiPlugin.LanguageMode.Value = "zh-Hant";
        check(UeiI18n.CategoryLabel("Entity") == "實體" && UeiI18n.CategoryLabel("Liquid") == "液體",
            "Entity and liquid category labels must use Traditional Chinese");
        check(UeiI18n.ItemCategoryLabel("medical") == "醫療用品" && UeiI18n.RecipeCategoryLabel("medicine") == "藥物"
            && UeiI18n.QualityLabel("cqfoliage", "fallback") == "纖維", "Category/recipe/quality lookups must use the Traditional table");
        check(UeiI18n.T("detail.empty") == "無製作配方" && UeiI18n.T("detail.emptyUses") == "無用途配方",
            "Traditional source and usage empty states must remain distinct");
        check(UeiI18n.Format("status.cheatEntitySpawned", "測試實體") == "已在所選位置生成 測試實體",
            "Traditional entity feedback must preserve the formatted name");
        check(UeiI18n.Format("acquisition.card.defaultAmount", 1000) == "預設 1000 mL", "Traditional liquid cards must preserve amount/units");

        const string fallbackKey = "i18n.fallback.fixture";
        english.Add(fallbackKey, "English fallback {0}");
        try
        {
            foreach (string mode in new[] { "zh", "zh-Hant" })
            {
                UeiPlugin.LanguageMode.Value = mode;
                check(UeiI18n.Format(fallbackKey, "value") == "English fallback value",
                    "A missing translation must safely fall back to English: " + mode);
            }
        }
        finally
        {
            english.Remove(fallbackKey);
        }
    }

    private static void NativeTranslations(Action<bool, string> check)
    {
        UeiPlugin.LanguageMode.Value = "zh-Hant";
        const string key = nameof(I18nTests);
        const string itemName = "原生物品（简体）";
        const string liquidName = "Native liquid";
        const string description = "<color=yellow>原文實體描述</color>";
        Locale.Items.Add(key, itemName);
        Locale.Other.Add(key, liquidName);
        Locale.Buildings.Add(key, description);
        try
        {
            check(UeiI18n.ItemText(key, "fallback") == itemName, "UI language must not convert native item text");
            check(UeiI18n.LiquidText(key, "fallback") == liquidName, "UI language must not replace native liquid text");
            check(UeiI18n.BuildingText(key, "fallback") == description, "UI language must preserve original entity rich text");
            check(UeiI18n.ItemText("i18n_missing_fixture", "fallback") == "fallback", "Traditional item misses must retain the fallback");
        }
        finally
        {
            Locale.Items.Remove(key);
            Locale.Other.Remove(key);
            Locale.Buildings.Remove(key);
        }
    }
}
