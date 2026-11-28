using AITokenUsage.Core.Models;

namespace AITokenUsage.Core.Presentation;

/// <summary>
/// Display-time view of a usage window. Claude reports resets_at = null while a window has not started
/// (nothing sent since the last reset), and a cached reading goes stale once its resets_at passes.
/// </summary>
public static class MeterWindow
{
    /// <summary>Widget-sized placeholder for a window that has not started.</summary>
    public const string CompactNotStartedText = "—";

    /// <summary>
    /// A percent meter whose reset time has passed is shown as reset: 0 %, no server severity and no reset time,
    /// until the next refresh brings the new window.
    /// </summary>
    public static UsageMeter AsOf(UsageMeter meter, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(meter);
        if (meter.TextOverride is not null || meter.ResetsAt is not { } resetsAt || resetsAt > now)
        {
            return meter;
        }

        return meter with { UsedPercent = 0, ResetsAt = null, ServerSeverity = null };
    }

    /// <summary>True when the window opens on first use and no reset time is known yet.</summary>
    public static bool IsNotStarted(UsageMeter meter)
    {
        ArgumentNullException.ThrowIfNull(meter);
        return meter.StartsOnUse && meter.TextOverride is null && meter.ResetsAt is null;
    }
}
