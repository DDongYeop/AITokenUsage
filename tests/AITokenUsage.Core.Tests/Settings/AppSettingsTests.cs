using AITokenUsage.Core.Settings;

namespace AITokenUsage.Core.Tests.Settings;

public class AppSettingsTests
{
    private static string[] Ids(AppSettings settings) => settings.Providers.Select(p => p.Id).ToArray();

    [Fact]
    public void Defaults_MatchTheSpec()
    {
        var settings = new AppSettings();

        Assert.Equal(1, settings.Version);
        Assert.Equal(["claude", "codex", "gemini", "copilot", "antigravity"], Ids(settings));
        Assert.All(settings.Providers, p => Assert.True(p.Enabled));
        Assert.True(settings.RotationEnabled);
        Assert.Equal(5, settings.RotationSeconds);
        Assert.True(settings.PauseOnHover);
        Assert.True(settings.SkipUnavailable);
        Assert.Null(settings.MonitorDeviceName);
        Assert.Null(settings.WidgetFontFamily);
        Assert.Equal(WidgetPlacement.LeftEdge, settings.Placement);
        Assert.Equal(ValueMode.Used, settings.ValueMode);
        Assert.Equal(TextColorMode.Auto, settings.TextColor);
        Assert.Equal(5, settings.RefreshMinutes);
        Assert.False(settings.StartWithWindows);
        Assert.True(settings.ShowTrayIcon);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData(" \t", null)]
    [InlineData("  맑은 고딕  ", "맑은 고딕")]
    public void Normalize_WidgetFontFamily(string? saved, string? expected)
    {
        var settings = new AppSettings { WidgetFontFamily = saved };

        Assert.Equal(expected, settings.Normalize().WidgetFontFamily);
    }

    [Fact]
    public void Normalize_AppendsMissingProvidersInCanonicalOrder_KeepingUserOrderFirst()
    {
        var settings = new AppSettings
        {
            Providers = [new ProviderSettings { Id = "copilot", Enabled = false, Line1Key = "monthly", Line2Key = "completions" }],
        };

        settings.Normalize();

        Assert.Equal(["copilot", "claude", "codex", "gemini", "antigravity"], Ids(settings));
        Assert.False(settings.Providers[0].Enabled);
        Assert.Equal("completions", settings.Providers[0].Line2Key);
        Assert.Equal(("session", "weekly"), (settings.Providers[1].Line1Key, settings.Providers[1].Line2Key));
        Assert.True(settings.Providers[1].Enabled);
    }

    [Fact]
    public void Normalize_RemovesUnknownIds()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = "unknown", Line1Key = "x", Line2Key = "y" },
                new ProviderSettings { Id = "", Line1Key = "x", Line2Key = "y" },
                new ProviderSettings { Id = "gemini", Line1Key = "flash-lite", Line2Key = "pro" },
            ],
        };

        settings.Normalize();

        Assert.Equal(["gemini", "claude", "codex", "copilot", "antigravity"], Ids(settings));
        Assert.Equal("flash-lite", settings.Providers[0].Line1Key);
    }

    [Fact]
    public void Normalize_RemovesDuplicates_FirstWins_IdsAreCaseInsensitive()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = " Claude ", Enabled = false, Line1Key = "weekly:fable", Line2Key = "weekly" },
                new ProviderSettings { Id = "claude", Enabled = true, Line1Key = "session", Line2Key = "session" },
                new ProviderSettings { Id = "CODEX", Line1Key = "5h", Line2Key = "weekly" },
            ],
        };

        settings.Normalize();

        Assert.Equal(["claude", "codex", "gemini", "copilot", "antigravity"], Ids(settings));
        Assert.False(settings.Providers[0].Enabled);
        Assert.Equal("weekly:fable", settings.Providers[0].Line1Key);
    }

    [Fact]
    public void Normalize_ReplacesBlankLineKeysWithDefaults_AndTrimsOthers()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = "claude", Line1Key = "", Line2Key = "  " },
                new ProviderSettings { Id = "codex", Line1Key = null!, Line2Key = " daily " },
                new ProviderSettings { Id = "gemini", Line1Key = "flash", Line2Key = "" },
                new ProviderSettings { Id = "copilot", Line1Key = "", Line2Key = "" },
            ],
        };

        settings.Normalize();

        Assert.Equal(("session", "weekly"), (settings.Providers[0].Line1Key, settings.Providers[0].Line2Key));
        Assert.Equal(("5h", "daily"), (settings.Providers[1].Line1Key, settings.Providers[1].Line2Key));
        Assert.Equal(("flash", "flash"), (settings.Providers[2].Line1Key, settings.Providers[2].Line2Key));
        Assert.Equal(("monthly", "reset"), (settings.Providers[3].Line1Key, settings.Providers[3].Line2Key));
    }

    [Fact]
    public void Normalize_HandlesNullListAndNullEntries()
    {
        var settings = new AppSettings { Providers = null! };
        settings.Normalize();
        Assert.Equal(["claude", "codex", "gemini", "copilot", "antigravity"], Ids(settings));

        var withNulls = new AppSettings { Providers = [null!, new ProviderSettings { Id = "gemini" }, null!] };
        withNulls.Normalize();
        Assert.Equal(["gemini", "claude", "codex", "copilot", "antigravity"], Ids(withNulls));
        Assert.Equal(("pro", "flash"), (withNulls.Providers[0].Line1Key, withNulls.Providers[0].Line2Key));
    }

    [Theory]
    [InlineData(-5, 2)]
    [InlineData(0, 2)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    [InlineData(5, 5)]
    [InlineData(30, 30)]
    [InlineData(60, 60)]
    [InlineData(61, 60)]
    [InlineData(int.MaxValue, 60)]
    public void Normalize_ClampsRotationSeconds(int input, int expected)
    {
        var settings = new AppSettings { RotationSeconds = input }.Normalize();

        Assert.Equal(expected, settings.RotationSeconds);
    }

    [Theory]
    [InlineData(int.MinValue, 2)]
    [InlineData(-3, 2)]
    [InlineData(0, 2)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    [InlineData(3, 2)]
    [InlineData(4, 5)]
    [InlineData(5, 5)]
    [InlineData(7, 5)]
    [InlineData(8, 10)]
    [InlineData(10, 10)]
    [InlineData(12, 10)]
    [InlineData(13, 15)]
    [InlineData(15, 15)]
    [InlineData(100, 15)]
    [InlineData(int.MaxValue, 15)]
    public void Normalize_SnapsRefreshMinutesToNearestChoice(int input, int expected)
    {
        var settings = new AppSettings { RefreshMinutes = input }.Normalize();

        Assert.Equal(expected, settings.RefreshMinutes);
    }

    [Fact]
    public void Normalize_ResetsUndefinedEnumsVersionAndBlankMonitor()
    {
        var settings = new AppSettings
        {
            Version = 0,
            Placement = (WidgetPlacement)42,
            ValueMode = (ValueMode)(-1),
            TextColor = (TextColorMode)9,
            MonitorDeviceName = "   ",
            MonitorId = " ",
        };

        settings.Normalize();

        Assert.Equal(AppSettings.CurrentVersion, settings.Version);
        Assert.Equal(WidgetPlacement.LeftEdge, settings.Placement);
        Assert.Equal(ValueMode.Used, settings.ValueMode);
        Assert.Equal(TextColorMode.Auto, settings.TextColor);
        Assert.Null(settings.MonitorDeviceName);
        Assert.Null(settings.MonitorId);
    }

    [Fact]
    public void Normalize_KeepsValidValuesAndInstances()
    {
        var settings = new AppSettings
        {
            Placement = WidgetPlacement.BeforeTray,
            ValueMode = ValueMode.Remaining,
            TextColor = TextColorMode.Dark,
            MonitorDeviceName = @"\\.\DISPLAY2",
            RotationEnabled = false,
            StartWithWindows = true,
        };
        ProviderSettings claude = settings.Providers[0];

        AppSettings returned = settings.Normalize();

        Assert.Same(settings, returned);
        Assert.Same(claude, settings.Providers[0]);
        Assert.Equal(WidgetPlacement.BeforeTray, settings.Placement);
        Assert.Equal(ValueMode.Remaining, settings.ValueMode);
        Assert.Equal(TextColorMode.Dark, settings.TextColor);
        Assert.Equal(@"\\.\DISPLAY2", settings.MonitorDeviceName);
        Assert.False(settings.RotationEnabled);
        Assert.True(settings.StartWithWindows);
    }

    [Fact]
    public void Clone_CopiesEverything_AndSharesNoMutableState()
    {
        var original = new AppSettings
        {
            Version = 1,
            Providers =
            [
                new ProviderSettings { Id = "gemini", Enabled = false, Line1Key = "flash-lite", Line2Key = "pro" },
                new ProviderSettings { Id = "claude", Enabled = true, Line1Key = "weekly:fable", Line2Key = "session" },
            ],
            RotationEnabled = false,
            RotationSeconds = 17,
            PauseOnHover = false,
            SkipUnavailable = false,
            MonitorDeviceName = @"\\.\DISPLAY2",
            MonitorId = @"\\?\DISPLAY#DEL41B4#5&1&0&UID1#{e6f07b5f-ee97-4a90-b076-33f57bf4eaa7}",
            Placement = WidgetPlacement.BeforeTray,
            ValueMode = ValueMode.Remaining,
            TextColor = TextColorMode.Light,
            RefreshMinutes = 10,
            StartWithWindows = true,
            ShowTrayIcon = false,
        };

        AppSettings clone = original.Clone();

        Assert.Equal(original.MonitorId, clone.MonitorId);
        Assert.NotSame(original, clone);
        Assert.NotSame(original.Providers, clone.Providers);
        Assert.Equal(original.Providers.Count, clone.Providers.Count);
        for (int i = 0; i < original.Providers.Count; i++)
        {
            Assert.NotSame(original.Providers[i], clone.Providers[i]);
            Assert.Equal(
                (original.Providers[i].Id, original.Providers[i].Enabled, original.Providers[i].Line1Key, original.Providers[i].Line2Key),
                (clone.Providers[i].Id, clone.Providers[i].Enabled, clone.Providers[i].Line1Key, clone.Providers[i].Line2Key));
        }

        Assert.Equal(
            (original.Version, original.RotationEnabled, original.RotationSeconds, original.PauseOnHover, original.SkipUnavailable,
             original.MonitorDeviceName, original.Placement, original.ValueMode, original.TextColor, original.RefreshMinutes,
             original.StartWithWindows, original.ShowTrayIcon),
            (clone.Version, clone.RotationEnabled, clone.RotationSeconds, clone.PauseOnHover, clone.SkipUnavailable,
             clone.MonitorDeviceName, clone.Placement, clone.ValueMode, clone.TextColor, clone.RefreshMinutes,
             clone.StartWithWindows, clone.ShowTrayIcon));

        // Mutating the clone (list order, entries, scalars) must not touch the original.
        (clone.Providers[0], clone.Providers[1]) = (clone.Providers[1], clone.Providers[0]);
        clone.Providers[0].Enabled = false;
        clone.Providers[0].Line1Key = "session";
        clone.Providers.Add(new ProviderSettings { Id = "codex", Line1Key = "5h", Line2Key = "weekly" });
        clone.RotationSeconds = 3;

        Assert.Equal(["gemini", "claude"], Ids(original));
        Assert.True(original.Providers[1].Enabled);
        Assert.Equal("weekly:fable", original.Providers[1].Line1Key);
        Assert.Equal(17, original.RotationSeconds);
    }

    [Fact]
    public void LanguageAndShowResetTime_DefaultsAreAutoAndTrue()
    {
        var settings = new AppSettings();

        Assert.Equal(AppSettings.LanguageAuto, settings.Language);
        Assert.Equal("auto", settings.Language);
        Assert.True(settings.ShowResetTime);
    }

    [Fact]
    public void Normalize_UnknownLanguage_BecomesAuto()
    {
        var settings = new AppSettings { Language = "xx" };

        settings.Normalize();

        Assert.Equal("auto", settings.Language);
    }

    [Fact]
    public void Normalize_KnownLanguage_IsKeptLowerCased()
    {
        var settings = new AppSettings { Language = " EN " };

        settings.Normalize();

        Assert.Equal(AppSettings.LanguageEnglish, settings.Language);
    }

    [Fact]
    public void Clone_CopiesLanguageAndShowResetTime()
    {
        var original = new AppSettings { Language = "en", ShowResetTime = false };

        AppSettings clone = original.Clone();

        Assert.Equal("en", clone.Language);
        Assert.False(clone.ShowResetTime);
    }

    [Fact]
    public void ShowDetailCard_DefaultsToTrue() => Assert.True(new AppSettings().ShowDetailCard);

    [Fact]
    public void Clone_CopiesShowDetailCard()
    {
        var original = new AppSettings { ShowDetailCard = false };

        Assert.False(original.Clone().ShowDetailCard);
    }

    [Fact]
    public void SystemMonitor_DefaultsToOff() => Assert.Equal(SystemMonitorMode.Off, new AppSettings().SystemMonitor);

    [Fact]
    public void Normalize_UndefinedSystemMonitor_BecomesOff()
    {
        var settings = new AppSettings { SystemMonitor = (SystemMonitorMode)42 };

        Assert.Equal(SystemMonitorMode.Off, settings.Normalize().SystemMonitor);
    }

    [Fact]
    public void Normalize_KeepsDefinedSystemMonitor()
    {
        var settings = new AppSettings { SystemMonitor = SystemMonitorMode.AlwaysBeside };

        Assert.Equal(SystemMonitorMode.AlwaysBeside, settings.Normalize().SystemMonitor);
    }

    [Fact]
    public void Clone_CopiesSystemMonitor()
    {
        var original = new AppSettings { SystemMonitor = SystemMonitorMode.CardOnly };

        Assert.Equal(SystemMonitorMode.CardOnly, original.Clone().SystemMonitor);
    }

    [Fact]
    public void Normalize_KeepsAccountIds_InPlace_AndAppendsMissingDefaultsAfterThem()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = "claude", Enabled = true, Line1Key = "session", Line2Key = "weekly" },
                new ProviderSettings { Id = "claude#k3x9q2", Enabled = false, Line1Key = "weekly", Line2Key = "session" },
                new ProviderSettings { Id = "codex#a1b2c3" },
            ],
        };

        settings.Normalize();

        Assert.Equal(["claude", "claude#k3x9q2", "codex#a1b2c3", "codex", "gemini", "copilot", "antigravity"], Ids(settings));
        Assert.False(settings.Providers[1].Enabled);
        Assert.Equal(("weekly", "session"), (settings.Providers[1].Line1Key, settings.Providers[1].Line2Key));
    }

    [Fact]
    public void Normalize_AccountIds_AreTrimmedAndLowerCased()
    {
        var settings = new AppSettings
        {
            Providers = [new ProviderSettings { Id = "  Claude#K3X9Q2 " }],
        };

        settings.Normalize();

        Assert.Equal("claude#k3x9q2", settings.Providers[0].Id);
    }

    [Fact]
    public void Normalize_AccountIds_BlankLinesGetTheKindDefaults()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = "claude#k3x9q2", Line1Key = "", Line2Key = " " },
                new ProviderSettings { Id = "codex#a1b2c3", Line1Key = null!, Line2Key = null! },
            ],
        };

        settings.Normalize();

        Assert.Equal(("session", "weekly"), (settings.Providers[0].Line1Key, settings.Providers[0].Line2Key));
        Assert.Equal(("5h", "weekly"), (settings.Providers[1].Line1Key, settings.Providers[1].Line2Key));
    }

    [Theory]
    [InlineData("gemini#k3x9q2")]
    [InlineData("claude#k3x9q")]
    [InlineData("claude#k3x9q22")]
    [InlineData("claude#k3x9q_")]
    [InlineData("claude#")]
    [InlineData("system")]
    public void Normalize_DropsMalformedAccountIds(string id)
    {
        var settings = new AppSettings
        {
            Providers = [new ProviderSettings { Id = "claude#k3x9q2" }, new ProviderSettings { Id = id }],
        };

        settings.Normalize();

        Assert.Equal(["claude#k3x9q2", "claude", "codex", "gemini", "copilot", "antigravity"], Ids(settings));
    }

    [Fact]
    public void Normalize_DropsDuplicateAccountIds_FirstWins()
    {
        var settings = new AppSettings
        {
            Providers =
            [
                new ProviderSettings { Id = "claude#k3x9q2", Enabled = false },
                new ProviderSettings { Id = "CLAUDE#k3x9q2", Enabled = true },
                new ProviderSettings { Id = "claude#a1b2c3" },
            ],
        };

        settings.Normalize();

        Assert.Equal(["claude#k3x9q2", "claude#a1b2c3", "claude", "codex", "gemini", "copilot", "antigravity"], Ids(settings));
        Assert.False(settings.Providers[0].Enabled);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(" \t\r\n ", null)]
    [InlineData("  Work bench  ", "Work bench")]
    [InlineData("Work\r\nbench", "Work bench")]
    public void Nickname_NormalizesOnAssignment(string? value, string? expected)
    {
        var provider = new ProviderSettings { Nickname = value };
        Assert.Equal(expected, provider.Nickname);
    }

    [Fact]
    public void Nickname_LengthLimitKeepsCompleteTextElements()
    {
        string prefix = new('x', ProviderSettings.MaxNicknameLength - 1);
        var provider = new ProviderSettings { Nickname = prefix + "🙌" };
        Assert.Equal(prefix, provider.Nickname);
        provider.Nickname = prefix + "e\u0301";
        Assert.Equal(prefix, provider.Nickname);
        provider.Nickname = prefix + "가나다";
        Assert.Equal(prefix + "가", provider.Nickname);
    }

    [Fact]
    public void Clone_CopiesAccountEntries()
    {
        var original = new AppSettings().Normalize();
        original.Providers.Insert(1, new ProviderSettings { Id = "claude#k3x9q2", Enabled = false, Line1Key = "weekly", Line2Key = "session" });

        AppSettings clone = original.Clone();

        Assert.Equal(Ids(original), Ids(clone));
        Assert.NotSame(original.Providers[1], clone.Providers[1]);
        Assert.False(clone.Providers[1].Enabled);
    }

    [Fact]
    public void Version_StaysOne()
    {
        Assert.Equal(1, AppSettings.CurrentVersion);
    }
}
