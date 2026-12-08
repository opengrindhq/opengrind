using OpenGrind.Core;
using System.Globalization;

namespace OpenGrind.Session;

/// The plan's use in a person's words: only whole percentages and dates, taken from what the plan's server said. A
/// number it didn't say is never made up: with no estimate there is no line.
public static partial class PlanUse
{
    /// What a session or a written report is: the things `PlanState.Estimates` has a typical use for.
    public enum Kind
    {
        Interview, Lesson, Report, Summary,
        /// A help session. Its estimate is optional; without it the lesson's stands in (`Estimate`).
        Help,
        /// A With AI practice. Only its own estimate: nothing stands in for it.
        Assisted,
    }

    extension(Kind kind)
    {
        internal int? Percent(PlanState? plan) => kind.Estimate(plan)?.Percent;

        /// The estimate shown for this kind, and the kind whose estimate it is: help's own, else the lesson's.
        internal (int Percent, Kind Of)? Estimate(PlanState? plan)
        {
            var e = plan?.Estimates;
            static (int, Kind)? of(int? percent, Kind kind) => percent is { } p ? (p, kind) : null;
            return kind switch
            {
                Kind.Interview => of(e?.Interview, Kind.Interview),
                Kind.Lesson => of(e?.Lesson, Kind.Lesson),
                Kind.Report => of(e?.Report, Kind.Report),
                Kind.Summary => of(e?.Summary, Kind.Summary),
                Kind.Help => of(e?.Help, Kind.Help) ?? of(e?.Lesson, Kind.Lesson),
                Kind.Assisted => of(e?.Assisted, Kind.Assisted),
                _ => null,
            };
        }
    }

    /// Where a use is drawn from now: the month while it has use left, else a pack. Null when neither is.
    internal enum SourceType { Month, Pack }

    internal static SourceType? Source(PlanState plan, DateTimeOffset now)
    {
        if (plan.MonthIsUsable(now)) return SourceType.Month;
        if (plan.PackIsUsable(now)) return SourceType.Pack;
        return null;
    }

    /// "about 3%", and "less than 1%" for a use the server rounded down to nothing.
    internal static string About(int percent) => percent <= 0 ? "less than 1%" : $"about {percent}%";

    /// Under Start: "An interview usually uses about 3% of this month. You have 63% left." Each half is left out when it isn't known:
    /// no estimate, no first half; nothing to run on, no second.
    public static string? StartNote(Kind kind, PlanState? plan, DateTimeOffset? now = null)
    {
        var at = now ?? DateTimeOffset.Now;
        if (plan is null || Source(plan, at) is not { } source) return null;
        var parts = new List<string>();
        if (kind.Estimate(plan) is var (percent, of))
        {
            var what = of switch
            {
                Kind.Lesson => "A lesson",
                Kind.Help => "Help",
                Kind.Assisted => "A With AI practice",
                _ => "An interview",
            };
            parts.Add($"{what} usually uses {About(percent)} of {(source == SourceType.Month ? "this month" : "your pack")}.");
        }
        if (LeftLine(plan, at) is { } left) parts.Add(left);
        return parts.Count == 0 ? null : string.Join(" ", parts);
    }

    /// "You have 63% left." From the month's use and the pack; with both, each by name.
    internal static string? LeftLine(PlanState plan, DateTimeOffset now)
    {
        var month = plan.MonthIsUsable(now) ? plan.MonthPercentLeft : null;
        var pack = plan.PackIsUsable(now) ? plan.Pack?.PercentLeft : null;
        return (month, pack) switch
        {
            ({ } m, { } p) => $"You have {m}% of the month and {p}% of your pack left.",
            ({ } m, null) => $"You have {m}% left.",
            (null, { } p) => $"You have {p}% of your pack left.",
            _ => null,
        };
    }

    /// Under a report's or summary's button: "Uses about 3% of this month (63% left → 60% left)". Counted as what is left, as the
    /// start note and the plan card count it, never below 0; the same for a pack.
    public static string? AfterLine(Kind kind, PlanState? plan, DateTimeOffset? now = null)
    {
        var at = now ?? DateTimeOffset.Now;
        if (plan is null || Source(plan, at) is not { } source || kind.Percent(plan) is not { } percent) return null;
        var before = source == SourceType.Month ? plan.MonthPercentLeft ?? 0 : plan.Pack?.PercentLeft ?? 0;
        var after = Math.Max(0, before - percent);
        var change = percent <= 0 ? "" : $" ({before}% left → {after}% left)";
        return $"Uses {About(percent)} of {(source == SourceType.Month ? "this month" : "your pack")}{change}";
    }
}

public sealed partial record ReportCostEstimate
{
    /// This estimate for a report or summary that runs on the plan, with the plan's own words about it. Anything not on the plan, or
    /// with no estimate from the server, comes back as it was.
    public ReportCostEstimate OnPlan(PlanState? plan, bool learn, DateTimeOffset? now = null)
    {
        if (Price is not PriceType.OnPlan) return this;
        return this with { PlanLine = PlanUse.AfterLine(learn ? PlanUse.Kind.Summary : PlanUse.Kind.Report, plan, now) };
    }
}

/// The plan's states in one set of words, used by the sheet, Setup's row, a failed call and the card alike.
public static partial class PlanWords
{
    public const string MonthUsedUpTitle = "This month's plan is used up";
    public const string PacksUsedUpTitle = "Your packs are used up";
    public const string NoPlanTitle = "You have no plan yet";
    public const string OnHoldTitle = "Your plan's payment failed";
    public const string CouldntCheckTitle = "Couldn't check your plan";
    public const string SignInTitle = "Sign in to use your plan";
    public const string SignInAgainTitle = "Your sign-in has expired";
    public const string UpdateRequiredTitle = "OpenGrind needs an update to use your plan";
    public const string RefusedTitle = "The plan isn't available for this account";

    /// A day as the plan's short lines say it: "Jan 8". The full date ("Jan 8, 2027") is `PlanFailure.DayText`.
    public static string ShortDay(DateTimeOffset date, TimeZoneInfo? timeZone = null, CultureInfo? locale = null) =>
        TimeZoneInfo.ConvertTime(date, timeZone ?? TimeZoneInfo.Local).ToString("MMM d", locale ?? CultureInfo.InvariantCulture);

    /// The used-up title for this plan: the month's, or the packs' when no month is running (a pack used up leaves no `pack`).
    public static string UsedUpTitle(PlanState? plan) => plan is { HasMonth: false } ? PacksUsedUpTitle : MonthUsedUpTitle;
}

/// What to say, and what to offer, when the plan has nothing to run on: its use is gone (402 `used_up`), there was never any
/// (402 `no_plan`), or the subscription is on hold after a failed payment.
public sealed record PlanChoiceSheet
{
    public enum KindType { UsedUp, NoPlan, OnHold }

    /// What each button does: open a checkout for a pack or the monthly plan, open the manage page to fix the payment, or go on with
    /// the person's own key.
    public enum Choice { BuyPack, GetMonthly, FixPayment, UseOwnKey }

    public KindType Kind { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    /// Buttons in order, the first the main one.
    public List<Choice> Choices { get; set; }

    public PlanChoiceSheet(KindType kind, string title, string message, List<Choice> choices)
    {
        Kind = kind; Title = title; Message = message; Choices = choices;
    }

    /// The sheet for `kind` as the plan stands: a 402 `no_plan` while the subscription is on hold is a payment to fix, never a
    /// second subscription (Swift's `kind(_:plan:)`).
    public static KindType KindFor(KindType kind, PlanState? plan) =>
        kind == KindType.NoPlan && plan?.Status == PlanState.StatusType.OnHold ? KindType.OnHold : kind;

    /// `inSession`: asked in the middle of a running session, which stays on the plan: a key chosen now is for the next one.
    public static PlanChoiceSheet Make(
        KindType asked, PlanState? plan, bool inSession = false, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        var kind = KindFor(asked, plan);
        var next = inSession ? " This session stays on the plan; your own key is used from the next one." : "";
        switch (kind)
        {
            case KindType.UsedUp:
            {
                var hasMonth = plan?.HasMonth ?? false;
                var date = plan?.ResetsText(timeZone, locale);
                string message;
                if (inSession)
                {
                    // The session that met it carries on: said first, then when the month comes back.
                    var day = plan?.ResetsDate is { } d ? PlanWords.ShortDay(d, timeZone, locale) : null;
                    var when = hasMonth && day is not null
                        ? (plan?.Status == PlanState.StatusType.Ending ? $" Your monthly plan ends on {day}." : $" It resets on {day}.")
                        : "";
                    return new PlanChoiceSheet(kind, PlanWords.UsedUpTitle(plan), "This session can finish." + when, [Choice.BuyPack, Choice.UseOwnKey]);
                }
                if (hasMonth)
                {
                    message = plan?.Status == PlanState.StatusType.Ending
                        ? "Your monthly plan ends" + (date is null ? "" : $" on {date}") + ", so it won't reset. You can buy a pack or use your own key."
                        : (date is null ? "You" : $"It resets on {date}. Until then, you") + " can buy a pack or use your own key.";
                }
                else
                {
                    message = "You can buy another pack or use your own key.";
                }
                return new PlanChoiceSheet(kind, PlanWords.UsedUpTitle(plan), message + next, [Choice.BuyPack, Choice.UseOwnKey]);
            }
            case KindType.NoPlan:
                return new PlanChoiceSheet(
                    kind, PlanWords.NoPlanTitle,
                    "Learn and Interview need the monthly plan or a pack, or your own key." + next,
                    [Choice.GetMonthly, Choice.BuyPack, Choice.UseOwnKey]);
            default:
                return new PlanChoiceSheet(
                    kind, PlanWords.OnHoldTitle,
                    "The monthly plan works again once the payment is fixed. A pack works meanwhile, or your own key." + next,
                    [Choice.FixPayment, Choice.BuyPack, Choice.UseOwnKey]);
        }
    }

    /// The button's words. In a running session, the own key is for the next one, and the button says so.
    public static string Label(Choice choice, bool inSession = false) => choice switch
    {
        Choice.BuyPack => "Buy a pack",
        Choice.GetMonthly => "Get the monthly plan",
        Choice.FixPayment => "Fix the payment",
        Choice.UseOwnKey => inSession ? "Use my own key from the next session" : "Use my own key",
        _ => throw new ArgumentOutOfRangeException(nameof(choice)),
    };

    public bool Equals(PlanChoiceSheet? other) =>
        other is not null && Kind == other.Kind && Title == other.Title && Message == other.Message && Choices.SequenceEqual(other.Choices);

    public override int GetHashCode() => HashCode.Combine(Kind, Title, Message, Choices.Count);
}


/// What can be bought, as the app shows it wherever someone chooses to buy: the name, the price and what it gives. Prices are words,
/// before tax; never an amount of AI.
public sealed record PlanOffer
{
    public PlanCheckoutKind Kind { get; set; }
    /// "Monthly plan", "6-month pack".
    public string Name { get; set; }
    /// "$20", "$10".
    public string Price { get; set; }
    /// "a month", "once".
    public string Per { get; set; }
    public List<string> Bullets { get; set; }
    /// The buy sheet's button: "Get the monthly plan", "Buy a pack".
    public string BuyTitle { get; set; }
    public string Id => RawEnum.Of(Kind);

    public PlanOffer(PlanCheckoutKind kind, string name, string price, string per, List<string> bullets, string buyTitle)
    {
        Kind = kind; Name = name; Price = price; Per = per; Bullets = bullets; BuyTitle = buyTitle;
    }

    public static readonly PlanOffer Monthly = new(
        PlanCheckoutKind.Monthly, "Monthly plan", "$20", "a month",
        ["A fresh share of use every month", "Cancel any time"], "Get the monthly plan");
    public static readonly PlanOffer Pack = new(
        PlanCheckoutKind.Pack, "6-month pack", "$10", "once",
        ["One share of use that lasts 6 months", "Tops up the monthly plan when it runs out"], "Buy a pack");
    /// Side by side, the monthly plan first.
    public static readonly List<PlanOffer> All = [Monthly, Pack];

    public static PlanOffer Offer(PlanCheckoutKind kind) => kind == PlanCheckoutKind.Monthly ? Monthly : Pack;

    /// The welcome sheet's line on the plan side.
    public const string WelcomeLine = "The plan pays for the AI, so you need no key. From $10.";
    /// Under the buy sheet's two tiles.
    public const string IncludedLine = "Both include the teacher and the mock interviewer, with models chosen for you. Works on every computer you sign in on. Prices are before tax.";
    /// Under Account's tiles, signed in.
    public const string PricesLine = "Prices are before tax. Payment opens in your browser.";

    public bool Equals(PlanOffer? other) =>
        other is not null && Kind == other.Kind && Name == other.Name && Price == other.Price && Per == other.Per
        && Bullets.SequenceEqual(other.Bullets) && BuyTitle == other.BuyTitle;

    public override int GetHashCode() => HashCode.Combine(Kind, Name, Price, Per, BuyTitle);
}

/// Account → OpenGrind plan: the plan's state in a title, a line, bars of what is left and the buttons, the same layout for every
/// state. Percentages and dates only: never money, tokens or a count of sessions.
public sealed record PlanCardWords
{
    /// "This month  63% left   resets Jan 8": what is left of the month or the pack.
    public sealed record Bar(string Label, string Left, string? Detail, double Fraction, string? Note, bool IsLow)
    {
        /// "This month", "Pack".
        public string Label { get; set; } = Label;
        /// "63% left".
        public string Left { get; set; } = Left;
        /// On the right: "resets Jan 8", "until Jun 2, 2027".
        public string? Detail { get; set; } = Detail;
        /// 0...1, how much is left.
        public double Fraction { get; set; } = Fraction;
        /// Under the bar: "Used after the month runs out."
        public string? Note { get; set; } = Note;
        /// Under 15% left: the bar turns amber.
        public bool IsLow { get; set; } = IsLow;
    }

    /// What a button does. Manage and Fix the payment open the payment company's page in the browser; the rest open the buy sheet.
    public enum Action { Manage, FixPayment, BuyPack, BuyAnotherPack, GetMonthly }

    /// "Monthly plan", "This month is used up", "6-month pack", "Your payment didn't go through", "You have no plan yet."
    public string Title { get; set; }
    /// Beside the title: "Active" (in green), "Cancelled".
    public string? Status { get; set; }
    public bool StatusIsGood { get; set; }
    /// Under the title: "Renews Jan 8, 2027".
    public string? Line { get; set; }
    /// The state is a warning (a failed payment): the card is tinted amber.
    public bool IsWarning { get; set; }
    public List<Bar> Bars { get; set; } = [];
    public List<Action> Actions { get; set; } = [];
    /// The filled button, when one leads.
    public Action? Primary { get; set; }
    /// The one button sits at the title's right, not in a row under the bars.
    public bool ActionBesideTitle { get; set; }
    /// No plan: the two offers are shown to choose from.
    public bool ShowsOffers { get; set; }

    public PlanCardWords(
        string title, string? status = null, bool statusIsGood = false, string? line = null, bool isWarning = false, List<Bar>? bars = null,
        List<Action>? actions = null, Action? primary = null, bool actionBesideTitle = false, bool showsOffers = false)
    {
        Title = title; Status = status; StatusIsGood = statusIsGood; Line = line; IsWarning = isWarning; Bars = bars ?? []; Actions = actions ?? [];
        Primary = primary; ActionBesideTitle = actionBesideTitle; ShowsOffers = showsOffers;
    }

    /// Under 15% left reads as low.
    public const int LowBelow = 15;

    public static PlanCardWords Make(PlanState? plan, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        plan ??= PlanState.Empty;
        var at = now ?? DateTimeOffset.Now;
        var full = plan.ResetsText(timeZone, locale);
        var @short = plan.ResetsDate is { } resets ? PlanWords.ShortDay(resets, timeZone, locale) : null;
        var packBar = plan.Pack is { } pack
            ? new Bar("Pack", $"{pack.PercentLeft}% left", plan.PackUntilText(timeZone, locale) is { } until ? $"until {until}" : null,
                pack.PercentLeft / 100.0, null, pack.PercentLeft < LowBelow)
            : null;
        Bar? monthBar()
        {
            if (plan.MonthPercentLeft is not { } left) return null;
            var detail = @short is null ? null : (plan.Status == PlanState.StatusType.Ending ? "ends " : "resets ") + @short;
            return new Bar("This month", $"{left}% left", detail, left / 100.0, null, left < LowBelow);
        }
        switch (plan.Status)
        {
            case PlanState.StatusType.OnHold:
                return new PlanCardWords("Your payment didn't go through", line: "The plan is paused until it's fixed.", isWarning: true,
                    bars: packBar is null ? [] : [packBar], actions: [Action.FixPayment], primary: Action.FixPayment, actionBesideTitle: true);
            case PlanState.StatusType.Active or PlanState.StatusType.Ending:
            {
                if (!plan.MonthIsUsable(at))
                {
                    List<Bar> month = monthBar() is { } m ? [m] : [];
                    if (packBar is not null && plan.PackIsUsable(at))
                    {
                        var withNote = packBar with { Note = @short is null ? null : $"Your pack carries you until {@short}." };
                        return new PlanCardWords("This month is used up", bars: [.. month, withNote]);
                    }
                    var when = @short is null ? "" : (plan.Status == PlanState.StatusType.Ending ? "It ends on " : "It resets on ") + @short + ". ";
                    return new PlanCardWords("This month is used up", line: when + "A pack carries you until then.", bars: month,
                        actions: [Action.BuyPack], actionBesideTitle: true);
                }
                List<Bar> bars = monthBar() is { } b ? [b] : [];
                if (packBar is not null) bars.Add(packBar with { Note = "Used after the month runs out." });
                if (plan.Status == PlanState.StatusType.Ending)
                {
                    var worksUntil = full is null ? "" : $"Works until {full}. ";
                    return new PlanCardWords("Monthly plan", status: "Cancelled", line: worksUntil + "To keep it, renew under Manage subscription.",
                        bars: bars, actions: [Action.Manage]);
                }
                return new PlanCardWords("Monthly plan", status: "Active", statusIsGood: true, line: full is null ? null : $"Renews {full}",
                    bars: bars, actions: [Action.Manage, Action.BuyPack]);
            }
            default:
            {
                if (packBar is null) return new PlanCardWords("You have no plan yet.", showsOffers: true);
                var title = plan.PackIsUsable(at) ? PlanOffer.Pack.Name : "Your pack is used up";
                return new PlanCardWords(title, bars: [packBar], actions: [Action.GetMonthly, Action.BuyAnotherPack]);
            }
        }
    }

    /// The plan answered 429 `daily_limit`: today's limit, and when it opens again in the person's own time. What is left of the month
    /// or the pack shows under it, as it was.
    public static PlanCardWords DailyLimit(PlanState? plan, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        var at = now ?? DateTimeOffset.Now;
        var words = Make(plan, at, timeZone, locale);
        var back = PlanFailure.TimeText(PlanFailure.NextMidnightUTC(at), timeZone, locale);
        var whose = plan is { HasMonth: false, Pack: not null } ? "Your pack" : "Your month";
        words.Title = "You've reached today's limit";
        words.Status = null;
        words.Line = $"It opens again at {back}. {whose} isn't affected.";
        words.IsWarning = false;
        words.Actions = [];
        words.Primary = null;
        words.ActionBesideTitle = false;
        words.ShowsOffers = false;
        words.Bars = [.. words.Bars.Select(bar => bar with { Note = null })];
        return words;
    }

    /// Nothing has been seen yet and the check failed.
    public static PlanCardWords CouldntCheck => new(PlanWords.CouldntCheckTitle, line: "Check your connection.");
    /// Nothing has been seen yet and the check is running: the card shows grey bars under this.
    public static PlanCardWords Checking => new("Checking your plan…");

    public bool Equals(PlanCardWords? other) =>
        other is not null && Title == other.Title && Status == other.Status && StatusIsGood == other.StatusIsGood && Line == other.Line
        && IsWarning == other.IsWarning && Bars.SequenceEqual(other.Bars) && Actions.SequenceEqual(other.Actions) && Primary == other.Primary
        && ActionBesideTitle == other.ActionBesideTitle && ShowsOffers == other.ShowsOffers;

    public override int GetHashCode() => HashCode.Combine(Title, Status, Line, Bars.Count, Actions.Count, Primary);
}

public static class PlanCardWordsExtensions
{
    extension(PlanCardWords.Action action)
    {
        public string Title => action switch
        {
            PlanCardWords.Action.Manage => "Manage subscription",
            PlanCardWords.Action.FixPayment => "Fix the payment",
            PlanCardWords.Action.BuyPack => "Buy a pack",
            PlanCardWords.Action.BuyAnotherPack => "Buy another pack",
            _ => "Get the monthly plan",
        };

        /// The button opens the browser itself, so it carries the external-link arrow.
        public bool OpensBrowser => action is PlanCardWords.Action.Manage or PlanCardWords.Action.FixPayment;
    }
}

/// The plan at a glance, for the sidebar's account row and its popover, and Models' one status line. Null from `Make` when there is
/// no month and no pack.
public sealed record PlanGlance
{
    /// The sidebar's 28 by 4 meter: what is left of the month while it runs, else of the pack.
    public int PercentLeft { get; set; }
    /// Under 15% left: amber, and the popover offers a pack.
    public bool IsLow { get; set; }
    /// "Monthly plan", "6-month pack".
    public string Title { get; set; }
    /// The popover's bar under the title: what is left of the month, or of the pack alone.
    public double Fraction { get; set; }
    /// Under the popover's bar: "63% left · resets Jan 8"; low, "8% left this month · resets Jan 8".
    public string Line { get; set; }
    /// The pack's row in the popover beside the month's: "80% left".
    public string? PackLeft { get; set; }
    public double? PackFraction { get; set; }
    /// Models' line: "Monthly plan · 63% left this month".
    public string ModelsLine { get; set; }

    public PlanGlance(int percentLeft, bool isLow, string title, double fraction, string line, string? packLeft, double? packFraction, string modelsLine)
    {
        PercentLeft = percentLeft; IsLow = isLow; Title = title; Fraction = fraction; Line = line; PackLeft = packLeft; PackFraction = packFraction;
        ModelsLine = modelsLine;
    }

    public static PlanGlance? Make(PlanState? plan, DateTimeOffset? now = null, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        if (plan is null || !(plan.HasMonth || plan.Pack is not null)) return null;
        var at = now ?? DateTimeOffset.Now;
        var @short = plan.ResetsDate is { } resets ? PlanWords.ShortDay(resets, timeZone, locale) : null;
        var until = plan.PackUntilText(timeZone, locale);
        if (plan.HasMonth)
        {
            var month = plan.MonthIsUsable(at) ? plan.MonthPercentLeft ?? 0 : 0;
            var pack = plan.Pack?.PercentLeft;
            var usable = plan.PackIsUsable(at);
            // A month that ran out with a pack still going: the pack carries on, and the meter shows it.
            var left = month == 0 && usable ? pack ?? 0 : month;
            var isLow = left < PlanCardWords.LowBelow;
            var resetsText = @short is null ? "" : (plan.Status == PlanState.StatusType.Ending ? " · ends " : " · resets ") + @short;
            var line = isLow ? $"{month}% left this month{resetsText}" : $"{month}% left{resetsText}";
            var models = month == 0
                ? "This month is used up" + (usable ? $" · Pack {pack ?? 0}% left" : "")
                : $"Monthly plan · {month}% left this month";
            return new PlanGlance(left, isLow, PlanOffer.Monthly.Name, month / 100.0, line,
                pack is { } p ? $"{p}% left" : null, pack is { } f ? f / 100.0 : null, models);
        }
        var packLeft = plan.PackIsUsable(at) ? plan.Pack?.PercentLeft ?? 0 : 0;
        return new PlanGlance(packLeft, packLeft < PlanCardWords.LowBelow, PlanOffer.Pack.Name, packLeft / 100.0,
            $"{packLeft}% left" + (until is null ? "" : $" · until {until}"), null, null,
            packLeft == 0 ? "Your pack is used up" : $"{PlanOffer.Pack.Name} · {packLeft}% left");
    }
}

public static partial class PlanWords
{
    /// Models' one line on the plan side: where the plan stands, read from what was last seen. Signed out, it never says a plan is
    /// there.
    public static string ModelsLine(PlanState? plan, bool signedIn, bool checking, DateTimeOffset? now = null)
    {
        if (!signedIn) return SignInTitle;
        if (plan is null) return checking ? "Checking your plan…" : CouldntCheckTitle;
        if (plan.Status == PlanState.StatusType.OnHold) return "Your payment didn't go through";
        return PlanGlance.Make(plan, now)?.ModelsLine ?? "You have no plan yet";
    }

    /// The sign-in sheet's last step on a computer where the account has a plan: "Your monthly plan is here. 63% left this month."
    /// Null with nothing bought: the sheet just closes.
    public static string? HereLine(PlanState? plan, DateTimeOffset? now = null)
    {
        if (plan is null) return null;
        if (plan.HasMonth)
        {
            var left = plan.MonthIsUsable(now ?? DateTimeOffset.Now) ? plan.MonthPercentLeft ?? 0 : 0;
            return $"Your monthly plan is here. {left}% left this month.";
        }
        if (plan.Pack is not { } pack) return null;
        return $"Your 6-month pack is here. {pack.PercentLeft}% left.";
    }

    /// The buy sheet's last step: its title and its bar's words, once the purchase is seen.
    public static (string Title, string Bar, double Fraction) BoughtWords(
        PlanCheckoutKind kind, PlanState? plan, TimeZoneInfo? timeZone = null, CultureInfo? locale = null)
    {
        if (kind == PlanCheckoutKind.Monthly)
        {
            var left = plan?.MonthPercentLeft ?? 100;
            var resets = plan?.ResetsText(timeZone, locale) is { } r ? $" · resets {r}" : "";
            return ("You're on the monthly plan", $"This month · {left}% left{resets}", left / 100.0);
        }
        var packLeft = plan?.Pack?.PercentLeft ?? 100;
        var until = plan?.PackUntilText(timeZone, locale) is { } u ? $" · until {u}" : "";
        return ("You have a 6-month pack", $"Pack · {packLeft}% left{until}", packLeft / 100.0);
    }

    /// Whether `now` shows the purchase of `kind` that wasn't there `before`: a month that wasn't running, or a pack that is new or
    /// has more left.
    public static bool ShowsPurchase(PlanCheckoutKind kind, PlanState? before, PlanState? now)
    {
        if (now is null) return false;
        if (kind == PlanCheckoutKind.Monthly) return now.HasMonth && before?.HasMonth != true;
        if (now.Pack is not { } pack) return false;
        if (before?.Pack is not { } was) return true;
        return pack.PercentLeft > was.PercentLeft || pack.Until != was.Until;
    }
}

public static partial class PlanUse
{
    /// The start sheet's line beside Start: "Runs on your plan · about 6% · 63% left". Each part after the first is left out when it
    /// isn't known.
    public static string StartLine(Kind kind, PlanState? plan, DateTimeOffset? now = null)
    {
        List<string> parts = ["Runs on your plan"];
        if (plan is null || Source(plan, now ?? DateTimeOffset.Now) is not { } source) return parts[0];
        if (kind.Estimate(plan) is var (percent, _)) parts.Add(About(percent));
        var left = source == SourceType.Month ? plan.MonthPercentLeft : plan.Pack?.PercentLeft;
        if (left is { } l) parts.Add($"{l}% left");
        return string.Join(" · ", parts);
    }
}
