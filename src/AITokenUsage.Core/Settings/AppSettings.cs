using AITokenUsage.Core.Accounts;
using AITokenUsage.Core.Localization;
using AITokenUsage.Core.Models;

namespace AITokenUsage.Core.Settings;

/// <summary>Persisted user settings (%APPDATA%\AITokenUsage\settings.json).</summary>
public sealed class AppSettings
{
    public const int CurrentVersion = 1;
    public const int MinRotationSeconds = 2;
    public const int MaxRotationSeconds = 60;

    public const string LanguageAuto = "auto";
    public const string LanguageKorean = "ko";
    public const string LanguageEnglish = "en";

    public int Version { get; set; } = CurrentVersion;

    /// <summary>Display order and per-provider options.</summary>
    public List<ProviderSettings> Providers { get; set; } = ProviderDefaults.CreateDefaultProviders();

    public bool RotationEnabled { get; set; } = true;

    /// <summary>2..60 seconds.</summary>
    public int RotationSeconds { get; set; } = 5;

    public bool PauseOnHover { get; set; } = true;

    public bool SkipUnavailable { get; set; } = true;

    /// <summary>null = primary monitor; otherwise a device name such as @"\\.\DISPLAY2".</summary>
    /// <remarks>Windows can renumber DISPLAYn across reboots, so <see cref="MonitorId"/> wins when it is known.</remarks>
    public string? MonitorDeviceName { get; set; }

    /// <summary>
    /// Stable monitor device interface path (EnumDisplayDevices + EDD_GET_DEVICE_INTERFACE_NAME) of the selected monitor;
    /// null for the primary monitor or a selection saved before 1.5.2.
    /// </summary>
    public string? MonitorId { get; set; }

    public WidgetPlacement Placement { get; set; } = WidgetPlacement.LeftEdge;

    public ValueMode ValueMode { get; set; } = ValueMode.Used;

    public ProviderIconStyle ProviderIconStyle { get; set; } = ProviderIconStyle.Classic;

    public TextColorMode TextColor { get; set; } = TextColorMode.Auto;

    /// <summary>Installed font family name, or null to use the platform's default widget font.</summary>
    public string? WidgetFontFamily { get; set; }
    public TextWeightMode TextWeight { get; set; } = TextWeightMode.Default;

    public bool SmoothWidgetText { get; set; }

    /// <summary>One of ProviderDefaults.RefreshChoicesMinutes (2, 5, 10, 15).</summary>
    public int RefreshMinutes { get; set; } = 5;

    public bool StartWithWindows { get; set; }

    public bool ShowTrayIcon { get; set; } = true;

    /// <summary>auto | ko | en</summary>
    public string Language { get; set; } = LanguageAuto;

    /// <summary>위젯에 초기화까지 남은 시간 열 표시</summary>
    public bool ShowResetTime { get; set; } = true;

    /// <summary>위젯에 마우스를 올리면 상세 카드 표시</summary>
    public bool ShowDetailCard { get; set; } = true;

    public bool RefreshOnHover { get; set; }

    /// <summary>PC 사용량(CPU·메모리) 표시 위치. 기본은 끄기.</summary>
    public SystemMonitorMode SystemMonitor { get; set; } = SystemMonitorMode.Off;

    /// <summary>
    /// Repairs this instance in place and returns it:
    /// unknown/duplicate provider ids are dropped (first one wins, ids are lower-cased; extra account ids like "claude#k3x9q2" are kept),
    /// missing providers are appended with defaults in canonical order, blank line keys get the
    /// provider defaults, RotationSeconds is clamped to 2..60, RefreshMinutes snaps to the nearest
    /// of 2/5/10/15, undefined enum values fall back to their defaults, a blank monitor name becomes null
    /// and an unknown Language becomes "auto".
    /// Existing ProviderSettings instances are kept (UI bindings stay valid).
    /// </summary>
    public AppSettings Normalize()
    {
        Version = CurrentVersion;
        Providers = NormalizeProviders(Providers);
        RotationSeconds = Math.Clamp(RotationSeconds, MinRotationSeconds, MaxRotationSeconds);
        RefreshMinutes = NearestRefreshChoice(RefreshMinutes);
        Language = LanguageResolver.Normalize(Language);
        WidgetFontFamily = string.IsNullOrWhiteSpace(WidgetFontFamily) ? null : WidgetFontFamily.Trim();

        if (!Enum.IsDefined(Placement))
        {
            Placement = WidgetPlacement.LeftEdge;
        }

        if (!Enum.IsDefined(ValueMode))
        {
            ValueMode = ValueMode.Used;
        }

        if (!Enum.IsDefined(ProviderIconStyle))
        {
            ProviderIconStyle = ProviderIconStyle.Classic;
        }

        if (!Enum.IsDefined(TextColor))
        {
            TextColor = TextColorMode.Auto;
        }

        if (!Enum.IsDefined(TextWeight))
        {
            TextWeight = TextWeightMode.Default;
        }

        if (!Enum.IsDefined(SystemMonitor))
        {
            SystemMonitor = SystemMonitorMode.Off;
        }

        if (string.IsNullOrWhiteSpace(MonitorDeviceName))
        {
            MonitorDeviceName = null;
        }

        if (string.IsNullOrWhiteSpace(MonitorId))
        {
            MonitorId = null;
        }

        return this;
    }

    /// <summary>
    /// Deep copy: a new Providers list holding new ProviderSettings instances; every other property is copied.
    /// Does not normalize. Used to hand an immutable-in-practice snapshot to a background save.
    /// </summary>
    public AppSettings Clone() => new()
    {
        Version = Version,
        Providers = Providers?.Select(p => p is null
            ? null!
            : new ProviderSettings { Id = p.Id, Nickname = p.Nickname, Enabled = p.Enabled, Line1Key = p.Line1Key, Line2Key = p.Line2Key }).ToList()!,
        RotationEnabled = RotationEnabled,
        RotationSeconds = RotationSeconds,
        PauseOnHover = PauseOnHover,
        SkipUnavailable = SkipUnavailable,
        MonitorDeviceName = MonitorDeviceName,
        MonitorId = MonitorId,
        Placement = Placement,
        ValueMode = ValueMode,
        ProviderIconStyle = ProviderIconStyle,
        TextColor = TextColor,
        WidgetFontFamily = WidgetFontFamily,
        TextWeight = TextWeight,
        SmoothWidgetText = SmoothWidgetText,
        RefreshMinutes = RefreshMinutes,
        StartWithWindows = StartWithWindows,
        ShowTrayIcon = ShowTrayIcon,
        Language = Language,
        ShowResetTime = ShowResetTime,
        ShowDetailCard = ShowDetailCard,
        RefreshOnHover = RefreshOnHover,
        SystemMonitor = SystemMonitor,
    };

    private static List<ProviderSettings> NormalizeProviders(List<ProviderSettings>? providers)
    {
        var result = new List<ProviderSettings>(ProviderIds.All.Count);
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (ProviderSettings? provider in providers ?? [])
        {
            if (provider is null)
            {
                continue;
            }

            string id = (provider.Id ?? "").Trim().ToLowerInvariant();
            if (!(ProviderIds.All.Contains(id) || AccountIds.IsAccountId(id)) || !seen.Add(id))
            {
                continue;
            }

            (string line1, string line2) = ProviderDefaults.DefaultLines(id);
            provider.Id = id;
            provider.Line1Key = string.IsNullOrWhiteSpace(provider.Line1Key) ? line1 : provider.Line1Key.Trim();
            provider.Line2Key = string.IsNullOrWhiteSpace(provider.Line2Key) ? line2 : provider.Line2Key.Trim();
            result.Add(provider);
        }

        foreach (string id in ProviderIds.All)
        {
            if (seen.Add(id))
            {
                result.Add(ProviderDefaults.CreateDefault(id));
            }
        }

        return result;
    }

    private static int NearestRefreshChoice(int minutes) =>
        ProviderDefaults.RefreshChoicesMinutes.MinBy(choice => Math.Abs((long)choice - minutes));
}
