internal static class UeiPanelVisibility
{
    private static bool _enabled = true;

    internal static bool Enabled => _enabled;

    internal static void Initialize(bool enabled)
    {
        _enabled = enabled;
    }

    internal static void SetEnabled(bool enabled)
    {
        _enabled = enabled;
    }

    internal static bool ShouldShow(bool inventoryOpen)
    {
        return inventoryOpen && _enabled;
    }
}
