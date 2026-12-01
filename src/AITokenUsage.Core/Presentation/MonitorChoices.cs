using System.Globalization;
using AITokenUsage.Core.Resources;

namespace AITokenUsage.Core.Presentation;

/// <summary>
/// A connected monitor in physical screen pixels (from System.Windows.Forms.Screen in the app). StableId is the
/// monitor's device interface path, which survives the DISPLAYn renumbering Windows can do across reboots.
/// </summary>
public sealed record MonitorDescriptor(string DeviceName, int Left, int Top, int Width, int Height, bool IsPrimary, string? StableId = null);

/// <summary>One monitor drop-down item. DeviceName null = "주 모니터" (follow the primary monitor).</summary>
public sealed record MonitorChoice(string? DeviceName, string Label, string? StableId = null);

public static class MonitorChoices
{
    public static string PrimaryLabel => Strings.MonitorPrimaryLabel;

    /// <summary>"주 모니터", then "모니터 N (W×H, 왼쪽|오른쪽|위|아래|주)" sorted left-to-right, then a disconnected saved choice.</summary>
    public static IReadOnlyList<MonitorChoice> Build(IReadOnlyList<MonitorDescriptor> monitors, string? selectedDeviceName, string? selectedId = null)
    {
        ArgumentNullException.ThrowIfNull(monitors);

        var result = new List<MonitorChoice> { new(null, PrimaryLabel) };
        MonitorDescriptor? primary = monitors.FirstOrDefault(m => m.IsPrimary);
        List<MonitorDescriptor> ordered = monitors.OrderBy(m => m.Left).ThenBy(m => m.Top).ToList();

        for (int i = 0; i < ordered.Count; i++)
        {
            MonitorDescriptor monitor = ordered[i];
            result.Add(new MonitorChoice(
                monitor.DeviceName,
                string.Format(
                    CultureInfo.CurrentCulture,
                    Strings.MonitorNameFormat,
                    i + 1,
                    monitor.Width,
                    monitor.Height,
                    Describe(monitor, primary)),
                monitor.StableId));
        }

        string? resolved = MonitorSelection.Resolve(selectedDeviceName, selectedId, monitors);
        bool selectedIsConnected = monitors.Any(m =>
            string.Equals(m.DeviceName, resolved, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(selectedDeviceName) && !selectedIsConnected)
        {
            result.Add(new MonitorChoice(
                selectedDeviceName,
                string.Format(CultureInfo.CurrentCulture, Strings.MonitorDisconnectedFormat, selectedDeviceName),
                selectedId));
        }

        return result;
    }

    /// <summary>
    /// Index of the saved selection (null name = primary entry); 0 when absent. A known <paramref name="id"/> wins over the
    /// name, which may now belong to another monitor.
    /// </summary>
    public static int IndexOf(IReadOnlyList<MonitorChoice> choices, string? deviceName, string? id = null)
    {
        ArgumentNullException.ThrowIfNull(choices);

        if (deviceName is not null && id is not null)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                if (string.Equals(choices[i].StableId, id, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
        }

        for (int i = 0; i < choices.Count; i++)
        {
            if (string.Equals(choices[i].DeviceName, deviceName, StringComparison.OrdinalIgnoreCase)
                && (id is null || choices[i].StableId is null))
            {
                return i;
            }
        }

        return 0;
    }

    private static string Describe(MonitorDescriptor monitor, MonitorDescriptor? primary)
    {
        if (monitor.IsPrimary)
        {
            return Strings.MonitorPositionPrimary;
        }

        if (primary is null)
        {
            return Strings.MonitorPositionSecondary;
        }

        int right = monitor.Left + monitor.Width;
        int bottom = monitor.Top + monitor.Height;
        int primaryRight = primary.Left + primary.Width;
        int primaryBottom = primary.Top + primary.Height;

        if (right <= primary.Left)
        {
            return Strings.MonitorPositionLeft;
        }

        if (monitor.Left >= primaryRight)
        {
            return Strings.MonitorPositionRight;
        }

        if (bottom <= primary.Top)
        {
            return Strings.MonitorPositionAbove;
        }

        return monitor.Top >= primaryBottom ? Strings.MonitorPositionBelow : Strings.MonitorPositionSecondary;
    }
}
