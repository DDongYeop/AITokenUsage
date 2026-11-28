using AITokenUsage.Core.Models;
using AITokenUsage.Core.Presentation;
using AITokenUsage.Core.Providers.Claude;
using AITokenUsage.Core.Settings;
using AITokenUsage.Core.Util;

namespace AITokenUsage.Core.Tests.Presentation;

public class MeterWindowTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 28, 5, 0, 0, TimeSpan.Zero);
    private static readonly TimeZoneInfo Seoul = TimeZoneInfo.CreateCustomTimeZone("KST", TimeSpan.FromHours(9), "KST", "KST");

    private static UsageMeter Session(double? percent, DateTimeOffset? resetsAt, bool startsOnUse = true, Severity? severity = null) =>
        new("session", "5h", "현재 세션 (5시간)", percent, resetsAt, severity, StartsOnUse: startsOnUse);

    [Fact]
    public void Parser_marks_claude_windows_as_starting_on_use_and_keeps_null_reset()
    {
        const string json = """
            { "five_hour": { "utilization": 0, "resets_at": null },
              "limits": [ { "kind": "session", "percent": 0, "resets_at": null },
                          { "kind": "weekly_all", "percent": 12, "resets_at": "2026-12-01T05:00:00Z" } ] }
            """;
        ClaudeUsageData data = ClaudeUsageParser.Parse(json, Now);

        UsageMeter session = Assert.Single(data.Meters, m => m.Key == "session");
        Assert.True(session.StartsOnUse);
        Assert.Null(session.ResetsAt);
        Assert.True(MeterWindow.IsNotStarted(session));
        Assert.False(MeterWindow.IsNotStarted(Assert.Single(data.Meters, m => m.Key == "weekly")));
    }

    [Fact]
    public void Not_started_window_shows_placeholder_in_widget_and_card()
    {
        UsageMeter meter = Session(0, null);

        WidgetRow widget = WidgetPanelBuilder.ToRow(meter, ValueMode.Used, false, Now);
        CardRow card = DetailCardBuilder.ToRow(meter, ValueMode.Used, Now, new ResetTimeFormatter(Seoul), false);

        Assert.Equal("0%", widget.Value);
        Assert.Equal(MeterWindow.CompactNotStartedText, widget.ResetText);
        Assert.Equal("사용 시 시작", card.ResetText);
    }

    [Fact]
    public void Meter_without_start_on_use_keeps_empty_reset_text()
    {
        UsageMeter meter = Session(0, null, startsOnUse: false);

        Assert.Equal("", WidgetPanelBuilder.ToRow(meter, ValueMode.Used, false, Now).ResetText);
        Assert.Equal("", DetailCardBuilder.ToRow(meter, ValueMode.Used, Now, new ResetTimeFormatter(Seoul), false).ResetText);
    }

    [Fact]
    public void Passed_reset_is_shown_as_a_fresh_window()
    {
        UsageMeter meter = Session(87, Now.AddMinutes(-3), severity: Severity.Critical);

        UsageMeter shown = MeterWindow.AsOf(meter, Now);
        Assert.Equal(0, shown.UsedPercent);
        Assert.Null(shown.ResetsAt);
        Assert.Null(shown.ServerSeverity);

        WidgetRow widget = WidgetPanelBuilder.ToRow(meter, ValueMode.Used, false, Now);
        Assert.Equal("0%", widget.Value);
        Assert.Equal(MeterWindow.CompactNotStartedText, widget.ResetText);
        Assert.Equal(Severity.Normal, widget.Severity);
    }

    [Fact]
    public void Future_reset_and_text_rows_are_unchanged()
    {
        UsageMeter future = Session(40, Now.AddHours(2));
        Assert.Same(future, MeterWindow.AsOf(future, Now));

        UsageMeter text = Session(null, Now.AddHours(-1)) with { TextOverride = "↻ 11/1" };
        Assert.Same(text, MeterWindow.AsOf(text, Now));
        Assert.Equal("2h", WidgetPanelBuilder.ToRow(future, ValueMode.Used, false, Now).ResetText);
    }
}
