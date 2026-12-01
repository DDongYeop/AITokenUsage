using AITokenUsage.Core.Presentation;
using AITokenUsage.Core.Settings;

namespace AITokenUsage.Taskbar;

/// <summary>Connected monitors with their stable ids, and the saved monitor selection resolved against them.</summary>
internal static class MonitorEnumerator
{
    public static MonitorDescriptor[] GetAll() =>
        System.Windows.Forms.Screen.AllScreens
            .Select(s => new MonitorDescriptor(
                s.DeviceName,
                s.Bounds.Left,
                s.Bounds.Top,
                s.Bounds.Width,
                s.Bounds.Height,
                s.Primary,
                TryGetId(s.DeviceName)))
            .ToArray();

    /// <summary>The current device name of the selected monitor; see <see cref="MonitorSelection.Resolve"/>.</summary>
    public static string? ResolveSelected(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.MonitorDeviceName is null
            ? null
            : MonitorSelection.Resolve(settings.MonitorDeviceName, settings.MonitorId, GetAll());
    }

    private static string? TryGetId(string deviceName)
    {
        try
        {
            return NativeMethods.TryGetMonitorInterfaceId(deviceName);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            return null;
        }
    }
}
