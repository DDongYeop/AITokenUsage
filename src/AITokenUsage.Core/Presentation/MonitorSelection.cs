namespace AITokenUsage.Core.Presentation;

/// <summary>
/// Maps the saved monitor selection to the current device name. Windows can renumber GDI device names (\\.\DISPLAYn)
/// across reboots, driver reloads and sleep, so a saved name alone can point at nothing, or at another monitor.
/// </summary>
public static class MonitorSelection
{
    /// <summary>
    /// null → follow the primary monitor. Otherwise the current device name of the selected monitor. When the selected
    /// monitor is not connected (yet), a key that matches no connected monitor: the taskbar lookup then falls back to the
    /// primary taskbar and keeps re-checking until the monitor appears.
    /// </summary>
    public static string? Resolve(string? savedDeviceName, string? savedId, IReadOnlyList<MonitorDescriptor> monitors)
    {
        ArgumentNullException.ThrowIfNull(monitors);
        if (string.IsNullOrWhiteSpace(savedDeviceName))
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(savedId))
        {
            return savedDeviceName; // saved before ids existed
        }

        if (monitors.FirstOrDefault(m => string.Equals(m.StableId, savedId, StringComparison.OrdinalIgnoreCase)) is { } byId)
        {
            return byId.DeviceName;
        }

        // Ids could not be read for the monitor holding the saved name: trust the name, as before.
        MonitorDescriptor? byName = monitors.FirstOrDefault(m =>
            string.Equals(m.DeviceName, savedDeviceName, StringComparison.OrdinalIgnoreCase));
        if (byName is { StableId: null })
        {
            return byName.DeviceName;
        }

        // The selected monitor is not connected; its old name may belong to another monitor now.
        return savedId;
    }

    /// <summary>The id to store for a selection saved by name only, when that name is connected and has an id.</summary>
    public static string? BackfillId(string? savedDeviceName, string? savedId, IReadOnlyList<MonitorDescriptor> monitors)
    {
        ArgumentNullException.ThrowIfNull(monitors);
        if (string.IsNullOrWhiteSpace(savedDeviceName) || !string.IsNullOrWhiteSpace(savedId))
        {
            return null;
        }

        return monitors.FirstOrDefault(m =>
            string.Equals(m.DeviceName, savedDeviceName, StringComparison.OrdinalIgnoreCase))?.StableId;
    }
}
