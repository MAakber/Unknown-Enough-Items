internal static class PanelVisibilityTests
{
    internal static void Run(Action<bool, string> check)
    {
        UeiPanelVisibility.Initialize(true);
        check(UeiPanelVisibility.ShouldShow(true), "Panel visibility defaults to on while the game inventory is open");
        check(!UeiPanelVisibility.ShouldShow(false), "Closing the native inventory always hides UEI");

        UeiPanelVisibility.SetEnabled(false);
        check(!UeiPanelVisibility.ShouldShow(true), "Manual hide suppresses UEI while leaving the inventory available");
        check(!UeiPanelVisibility.ShouldShow(false), "Closing Tab must not change the saved hidden choice");
        check(!UeiPanelVisibility.ShouldShow(true), "Reopening Tab must preserve the previous hidden choice");
        UeiPlugin.LanguageMode.Value = "zh";
        check(UeiI18n.T("button.showPanel") == "显示 UEI 面板", "Simplified Chinese can rediscover the hidden panel from its toggle");
        UeiPlugin.LanguageMode.Value = "zh-Hant";
        check(UeiI18n.T("button.showPanel") == "顯示 UEI 面板", "Traditional Chinese can rediscover the hidden panel from its toggle");
        UeiPlugin.LanguageMode.Value = "en";
        check(UeiI18n.T("button.showPanel") == "Show UEI panel", "English can rediscover the hidden panel from its toggle");

        UeiPanelVisibility.SetEnabled(true);
        check(UeiPanelVisibility.ShouldShow(true), "Manual show restores UEI immediately while the inventory is open");
        check(!UeiPanelVisibility.ShouldShow(false), "Manual show must not bypass the native inventory visibility condition");

        UeiPanelVisibility.Initialize(false);
        check(!UeiPanelVisibility.ShouldShow(true), "Plugin startup restores a previously saved hidden preference");
        UeiPanelVisibility.Initialize(true);
        check(UeiPanelVisibility.ShouldShow(true), "Plugin startup restores a previously saved visible preference");
        UeiPlugin.LanguageMode.Value = "zh";
        Console.WriteLine("PASS: persistent manual panel visibility follows inventory open/close without changing its saved choice");
    }
}
