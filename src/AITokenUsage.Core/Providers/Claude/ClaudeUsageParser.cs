using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using AITokenUsage.Core.Models;
using AITokenUsage.Core.Resources;
using AITokenUsage.Core.Util;

namespace AITokenUsage.Core.Providers.Claude;

/// <summary>Meters and the optional extra-usage line parsed from GET /api/oauth/usage.</summary>
public sealed record ClaudeUsageData(IReadOnlyList<UsageMeter> Meters, string? ExtraLine)
{
    public ResetPassBalance? ResetPasses { get; init; }
}

/// <summary>
/// Lenient parser for the Claude OAuth usage body (docs/research/claude-usage-api.md §2).
/// limits[] wins, legacy window keys are the fallback, and each limits[] row is parsed in isolation.
/// </summary>
public static partial class ClaudeUsageParser
{
    public const string SessionKey = "session";
    public const string WeeklyKey = "weekly";
    public const string ScopedKeyPrefix = "weekly:";
    public const string SessionShortLabel = "5h";
    public static string SessionLongLabel => Strings.ClaudeSessionLong;
    public static string WeeklyShortLabel => Strings.LabelWeekShort;
    public static string WeeklyLongLabel => Strings.ClaudeWeeklyLong;

    private sealed record LimitRow(string Kind, double Percent, DateTimeOffset? ResetsAt, Severity? Severity, string? ScopeName);

    private sealed record Window(double? Utilization, DateTimeOffset? ResetsAt);

    /// <exception cref="JsonException">The body is not JSON or its root is not an object.</exception>
    public static ClaudeUsageData Parse(string json) => Parse(json, DateTimeOffset.UtcNow);

    public static ClaudeUsageData Parse(string json, DateTimeOffset now)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("Usage body root is not a JSON object.");
        }

        List<LimitRow> rows = ReadLimitRows(root);
        var meters = new List<UsageMeter>();
        var usedKeys = new HashSet<string>(StringComparer.Ordinal);

        AddHeadline(meters, usedKeys, rows, root, "session", "five_hour", SessionKey, SessionShortLabel, SessionLongLabel);
        AddHeadline(meters, usedKeys, rows, root, "weekly_all", "seven_day", WeeklyKey, WeeklyShortLabel, WeeklyLongLabel);

        foreach (LimitRow row in rows)
        {
            if (row.Kind.Equals("weekly_scoped", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(row.ScopeName))
            {
                AddScoped(meters, usedKeys, row.ScopeName.Trim(), row.Percent, row.ResetsAt, row.Severity);
            }
        }

        if (ReadWindow(root, "seven_day_sonnet") is { } sonnet)
        {
            AddScoped(meters, usedKeys, "Sonnet", sonnet.Utilization, sonnet.ResetsAt, null);
        }

        if (ReadWindow(root, "seven_day_opus") is { } opus)
        {
            AddScoped(meters, usedKeys, "Opus", opus.Utilization, opus.ResetsAt, null);
        }

        return new ClaudeUsageData(meters, ReadExtraLine(root)) { ResetPasses = ReadResetPasses(root, now) };
    }

    private static ResetPassBalance? ReadResetPasses(JsonElement root, DateTimeOffset now)
    {
        if (Json.Obj(root, "cedar_ember") is not { } offer || Json.Bool(offer, "eligible") != true ||
            Json.Arr(offer, "grants") is not { } grants)
            return null;

        var passes = new List<ResetPass>();
        int count = 0;
        foreach (var grant in grants.EnumerateArray())
        {
            if (Json.Bool(grant, "paused") is true) continue;
            if (grant.ValueKind != JsonValueKind.Object ||
                !grant.TryGetProperty("resets_left", out var left) || left.ValueKind != JsonValueKind.Number ||
                !left.TryGetInt32(out int remaining) || remaining < 0)
                return null;
            if (remaining == 0) continue;

            var start = ResetPassFields.Timestamp(grant, "starts_at");
            var end = ResetPassFields.Timestamp(grant, "ends_at");
            if (start > now || end <= now) continue;
            // A banked grant can require hitting a limit before redemption (usable_now=false).
            // Without its active window or affirmative usability, ownership at this instant is unknown.
            if (Json.Bool(grant, "paused") is not false ||
                ((start is null || end is null) && Json.Bool(grant, "usable_now") != true))
                return null;
            if (remaining > int.MaxValue - count) return null;
            if (grant.TryGetProperty("resets_total", out var total) &&
                (total.ValueKind != JsonValueKind.Number || !total.TryGetInt32(out var issued) || remaining > issued))
                return null;
            count += remaining;
            // A grant can contain several identical passes. Bound allocation for anomalous counts.
            var pass = new ResetPass(Json.Str(grant, "label"), end);
            passes.AddRange(Enumerable.Repeat(pass, Math.Min(remaining, 1024 - passes.Count)));
        }
        return new ResetPassBalance(count, passes);
    }

    /// <summary>"team" + "default_claude_max_5x" → "Team · Max 5x"; "max" + "..._max_20x" → "Max 20x".</summary>
    public static string? FormatPlanLabel(string? subscriptionType, string? rateLimitTier)
    {
        string? plan = string.IsNullOrWhiteSpace(subscriptionType) ? null : Capitalize(subscriptionType.Trim());

        string? multiplier = null;
        if (!string.IsNullOrEmpty(rateLimitTier) && MaxTierRegex().Match(rateLimitTier) is { Success: true } match)
        {
            multiplier = "Max " + match.Groups[1].Value.ToLowerInvariant();
        }

        if (plan is null)
        {
            return multiplier;
        }

        if (multiplier is null)
        {
            return plan;
        }

        return plan.Equals("Max", StringComparison.OrdinalIgnoreCase) ? multiplier : plan + " · " + multiplier;
    }

    /// <summary>True for Anthropic-format errors: {"error":{"type":"..."}}.</summary>
    public static bool IsAnthropicErrorBody(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return false;
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(body);
            JsonElement root = document.RootElement;
            return root.ValueKind == JsonValueKind.Object
                && Json.Obj(root, "error") is { } error
                && !string.IsNullOrEmpty(Json.Str(error, "type"));
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public static Severity? ParseSeverity(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "normal" => Severity.Normal,
        "warning" => Severity.Warning,
        "critical" => Severity.Critical,
        _ => null,
    };

    /// <summary>resets_at jitters by about 1 s between calls, so round to the nearest minute (UTC).</summary>
    public static DateTimeOffset RoundToMinute(DateTimeOffset value)
    {
        long utcTicks = value.UtcTicks;
        if (utcTicks > DateTimeOffset.MaxValue.UtcTicks - TimeSpan.TicksPerMinute)
        {
            return value.ToUniversalTime();
        }

        long minutes = (utcTicks + TimeSpan.TicksPerMinute / 2) / TimeSpan.TicksPerMinute;
        return new DateTimeOffset(minutes * TimeSpan.TicksPerMinute, TimeSpan.Zero);
    }

    public static string Slug(string displayName) =>
        WhitespaceRegex().Replace(displayName.Trim().ToLowerInvariant(), "-");

    private static void AddHeadline(
        List<UsageMeter> meters,
        HashSet<string> usedKeys,
        List<LimitRow> rows,
        JsonElement root,
        string kind,
        string legacyWindowName,
        string key,
        string shortLabel,
        string longLabel)
    {
        LimitRow? row = rows.Find(r => r.Kind.Equals(kind, StringComparison.OrdinalIgnoreCase));
        if (row is not null)
        {
            meters.Add(new UsageMeter(key, shortLabel, longLabel, row.Percent, row.ResetsAt, row.Severity, StartsOnUse: true));
            usedKeys.Add(key);
        }
        else if (ReadWindow(root, legacyWindowName) is { } window)
        {
            meters.Add(new UsageMeter(key, shortLabel, longLabel, window.Utilization, window.ResetsAt, StartsOnUse: true));
            usedKeys.Add(key);
        }
    }

    private static void AddScoped(
        List<UsageMeter> meters,
        HashSet<string> usedKeys,
        string name,
        double? percent,
        DateTimeOffset? resetsAt,
        Severity? severity)
    {
        string key = ScopedKeyPrefix + Slug(name);
        if (!usedKeys.Add(key))
        {
            return; // the first row with a given slug wins
        }

        meters.Add(new UsageMeter(
            key,
            string.Format(CultureInfo.CurrentCulture, Strings.ClaudeScopedShortFormat, FirstTwoTextElements(name)),
            string.Format(CultureInfo.CurrentCulture, Strings.ClaudeScopedLongFormat, name),
            percent,
            resetsAt,
            severity,
            StartsOnUse: true));
    }

    private static List<LimitRow> ReadLimitRows(JsonElement root)
    {
        var rows = new List<LimitRow>();
        if (Json.Arr(root, "limits") is not { } limits)
        {
            return rows; // null: the server predates limits[]
        }

        foreach (JsonElement entry in limits.EnumerateArray())
        {
            try
            {
                if (TryReadLimitRow(entry) is { } row)
                {
                    rows.Add(row);
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or FormatException or ArgumentException or JsonException)
            {
                // One malformed row must not drop its siblings.
            }
        }

        return rows;
    }

    private static LimitRow? TryReadLimitRow(JsonElement entry)
    {
        if (entry.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        string? kind = Json.Str(entry, "kind");
        double? percent = NumberOnly(entry, "percent");
        if (string.IsNullOrWhiteSpace(kind) || percent is null)
        {
            return null;
        }

        return new LimitRow(
            kind,
            percent.Value,
            ReadResetsAt(entry),
            ParseSeverity(Json.Str(entry, "severity")),
            ReadScopeName(entry));
    }

    private static string? ReadScopeName(JsonElement entry)
    {
        if (Json.Obj(entry, "scope") is not { } scope)
        {
            return null;
        }

        string? modelName = Json.Obj(scope, "model") is { } model ? Json.Str(model, "display_name") : null;
        if (!string.IsNullOrWhiteSpace(modelName))
        {
            return modelName;
        }

        return Json.Obj(scope, "surface") is { } surface ? Json.Str(surface, "display_name") : null;
    }

    private static Window? ReadWindow(JsonElement root, string name) =>
        Json.Obj(root, name) is { } window
            ? new Window(NumberOnly(window, "utilization"), ReadResetsAt(window))
            : null;

    /// <summary>Only JSON numbers count as percentages (strings and booleans are ignored).</summary>
    private static double? NumberOnly(JsonElement obj, string name) =>
        obj.TryGetProperty(name, out JsonElement value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetDouble(out double number)
        && double.IsFinite(number)
            ? number
            : null;

    private static DateTimeOffset? ReadResetsAt(JsonElement obj)
    {
        string? text = Json.Str(obj, "resets_at");
        return text is not null
            && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out DateTimeOffset value)
                ? RoundToMinute(value)
                : null;
    }

    /// <summary>extra_usage amounts are minor units of currency; divide by 10^decimal_places (default 100).</summary>
    private static string? ReadExtraLine(JsonElement root)
    {
        if (Json.Obj(root, "extra_usage") is not { } extra || Json.Bool(extra, "is_enabled") != true)
        {
            return null;
        }

        int decimals = 2;
        if (NumberOnly(extra, "decimal_places") is { } places && places >= 0 && places <= 6 && places == Math.Floor(places))
        {
            decimals = (int)places;
        }

        double divisor = Math.Pow(10, decimals);
        string? rawCurrency = Json.Str(extra, "currency");
        string currency = string.IsNullOrWhiteSpace(rawCurrency) ? "USD" : rawCurrency.Trim().ToUpperInvariant();

        double used = (NumberOnly(extra, "used_credits") ?? 0) / divisor;
        string line = string.Format(CultureInfo.CurrentCulture, Strings.ClaudeExtraUsageFormat, Money(used, currency, decimals));

        if (NumberOnly(extra, "monthly_limit") is { } limitMinor)
        {
            line += " / " + Money(limitMinor / divisor, currency, decimals);
        }

        if (Json.Bool(extra, "spend_limit_reached") == true)
        {
            line += Strings.ClaudeExtraLimitReachedSuffix;
        }

        return line;
    }

    private static string Money(double amount, string currency, int decimals)
    {
        string number = amount.ToString("N" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        return currency == "USD" ? "$" + number : number + " " + currency;
    }

    private static string Capitalize(string value) =>
        value.Length == 0 ? value : char.ToUpperInvariant(value[0]) + value[1..].ToLowerInvariant();

    private static string FirstTwoTextElements(string name)
    {
        var info = new StringInfo(name);
        return info.LengthInTextElements <= 2 ? name : info.SubstringByTextElements(0, 2);
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"max_(\d+x)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex MaxTierRegex();
}
