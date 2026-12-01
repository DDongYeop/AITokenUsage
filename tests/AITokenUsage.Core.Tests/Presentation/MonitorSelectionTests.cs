using AITokenUsage.Core.Presentation;

namespace AITokenUsage.Core.Tests.Presentation;

public class MonitorSelectionTests
{
    private const string DellId = @"\\?\DISPLAY#DEL41B4#5&1a2b3c&0&UID4352#{e6f07b5f-ee97-4a90-b076-33f57bf4eaa7}";
    private const string LgId = @"\\?\DISPLAY#GSM5B7F#5&1a2b3c&0&UID4353#{e6f07b5f-ee97-4a90-b076-33f57bf4eaa7}";

    private static MonitorDescriptor Monitor(string name, int left, bool primary, string? id) =>
        new(name, left, 0, 1920, 1080, primary, id);

    [Fact]
    public void Primary_selection_stays_null() =>
        Assert.Null(MonitorSelection.Resolve(null, null, [Monitor(@"\\.\DISPLAY1", 0, true, LgId)]));

    [Fact]
    public void Renumbered_monitor_is_found_by_its_id()
    {
        // Saved as DISPLAY2; after a reboot Windows named the same Dell DISPLAY3 and gave DISPLAY2 to the primary LG.
        MonitorDescriptor[] monitors = [Monitor(@"\\.\DISPLAY2", 0, true, LgId), Monitor(@"\\.\DISPLAY3", 1920, false, DellId)];

        Assert.Equal(@"\\.\DISPLAY3", MonitorSelection.Resolve(@"\\.\DISPLAY2", DellId, monitors));
    }

    [Fact]
    public void Disconnected_monitor_does_not_take_another_monitors_name()
    {
        MonitorDescriptor[] monitors = [Monitor(@"\\.\DISPLAY2", 0, true, LgId)];

        string? resolved = MonitorSelection.Resolve(@"\\.\DISPLAY2", DellId, monitors);

        Assert.NotNull(resolved);
        Assert.DoesNotContain(monitors, m => string.Equals(m.DeviceName, resolved, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Name_is_used_when_ids_cannot_be_read_or_were_never_saved()
    {
        MonitorDescriptor[] noIds = [Monitor(@"\\.\DISPLAY1", 0, true, null), Monitor(@"\\.\DISPLAY2", 1920, false, null)];

        Assert.Equal(@"\\.\DISPLAY2", MonitorSelection.Resolve(@"\\.\DISPLAY2", DellId, noIds));
        Assert.Equal(@"\\.\DISPLAY2", MonitorSelection.Resolve(@"\\.\DISPLAY2", null, [Monitor(@"\\.\DISPLAY2", 0, false, DellId)]));
    }

    [Fact]
    public void Backfill_takes_the_id_of_the_connected_name_only_once()
    {
        MonitorDescriptor[] monitors = [Monitor(@"\\.\DISPLAY1", 0, true, LgId), Monitor(@"\\.\DISPLAY2", 1920, false, DellId)];

        Assert.Equal(DellId, MonitorSelection.BackfillId(@"\\.\DISPLAY2", null, monitors));
        Assert.Null(MonitorSelection.BackfillId(@"\\.\DISPLAY2", DellId, monitors));
        Assert.Null(MonitorSelection.BackfillId(@"\\.\DISPLAY5", null, monitors));
        Assert.Null(MonitorSelection.BackfillId(null, null, monitors));
    }

    [Fact]
    public void Settings_dropdown_selects_the_renumbered_monitor_not_its_old_name()
    {
        MonitorDescriptor[] monitors = [Monitor(@"\\.\DISPLAY2", 0, true, LgId), Monitor(@"\\.\DISPLAY3", 1920, false, DellId)];

        IReadOnlyList<MonitorChoice> choices = MonitorChoices.Build(monitors, @"\\.\DISPLAY2", DellId);
        int index = MonitorChoices.IndexOf(choices, @"\\.\DISPLAY2", DellId);

        Assert.Equal(3, choices.Count); // primary entry + two monitors, no "disconnected" entry
        Assert.Equal(@"\\.\DISPLAY3", choices[index].DeviceName);
        Assert.Equal(DellId, choices[index].StableId);
    }

    [Fact]
    public void Settings_dropdown_keeps_a_disconnected_selection_with_its_id()
    {
        MonitorDescriptor[] monitors = [Monitor(@"\\.\DISPLAY2", 0, true, LgId)];

        IReadOnlyList<MonitorChoice> choices = MonitorChoices.Build(monitors, @"\\.\DISPLAY2", DellId);
        MonitorChoice selected = choices[MonitorChoices.IndexOf(choices, @"\\.\DISPLAY2", DellId)];

        Assert.Equal(3, choices.Count);
        Assert.Equal(DellId, selected.StableId);
        Assert.Equal(2, MonitorChoices.IndexOf(choices, @"\\.\DISPLAY2", DellId)); // not the LG that now owns DISPLAY2
    }
}
