using System.Globalization;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// The app's own notices about sharing, never the system's: the goal's interview has passed, a post went live, a post needs one change, people
/// found a post helpful. Each shows once, at the bottom right of the page, until it's closed or acted on.
public sealed record ShareNotice(ShareNotice.KindType Kind, string Company, int? Post)
{
    public abstract record KindType
    {
        /// The goal's interview date was two days ago or more.
        public sealed record Goal(DateTimeOffset Date) : KindType;
        public sealed record Live : KindType;
        public sealed record Refused(string? Reason) : KindType;
        public sealed record Helpful(int Count) : KindType;
    }

    public string Id => Kind switch
    {
        KindType.Goal goal => $"goal:{Company}:{ShareNoticeRules.DayKey(goal.Date)}",
        KindType.Live => $"live:{Post ?? 0}",
        KindType.Refused => $"refused:{Post ?? 0}",
        _ => $"helpful:{Post ?? 0}",
    };

    /// The goal's ask about this company's interview.
    public bool IsGoalAsk(string company) => Kind is KindType.Goal && Company == company;

    /// Whether the notice has buttons under its words.
    public bool HasActions => Kind is KindType.Goal or KindType.Refused;

    public string Title(string companyName) => Kind switch
    {
        KindType.Goal goal => $"Your {companyName} interview was on {ShareNoticeRules.DayWords(goal.Date)}. How did it go?",
        KindType.Live => $"Your {companyName} interview is live",
        KindType.Refused => "One change before it goes live",
        KindType.Helpful helpful => $"{helpful.Count} people found your {companyName} interview helpful",
        _ => "",
    };

    public string? Message => Kind switch
    {
        KindType.Goal => "Share what they asked. It takes 2 minutes and helps the next person.",
        KindType.Live => "Thanks for helping the next person.",
        KindType.Refused refused => refused.Reason ?? "It didn't pass the review.",
        _ => null,
    };
}

public static class ShareNoticeRules
{
    /// A post's helpful count that earns its one notice.
    public const int HelpfulThreshold = 5;
    /// The goal's notice waits this many days after the interview.
    public const int DaysAfterGoal = 2;

    /// What `/v1/me` changed about your posts: one that went live, and one the review didn't publish, with its reason. A post the app already
    /// knew the state of says nothing again.
    public static List<ShareNotice> FromStatusChanges(List<LocalProgress.MyPost> mine, List<CommunityClient.PostState> states) =>
        [.. states.Select(state =>
        {
            if (mine.FirstOrDefault(m => m.Experience.Id == state.Id) is not { } post || post.Status == state.Status) return null;
            return state.Status switch
            {
                "live" => new ShareNotice(new ShareNotice.KindType.Live(), post.Experience.Company, state.Id),
                // Only a post on its way in can be refused; a live post hidden later (by readers' flags) says nothing.
                "hidden" when post.Status is "held" or "unsent" => new ShareNotice(new ShareNotice.KindType.Refused(state.Reason), post.Experience.Company, state.Id),
                _ => null,
            };
        }).OfType<ShareNotice>()];

    /// Your live posts that people found helpful enough, once each: `told` holds the posts already said.
    public static List<ShareNotice> Helpful(List<LocalProgress.MyPost> mine, Func<int, int?> count, HashSet<int> told) =>
        [.. mine.Select(post =>
        {
            var id = post.Experience.Id;
            if (post.Status != "live" || told.Contains(id) || count(id) is not { } helpful || helpful < HelpfulThreshold) return null;
            return new ShareNotice(new ShareNotice.KindType.Helpful(helpful), post.Experience.Company, id);
        }).OfType<ShareNotice>()];

    /// Past this many days the goal is stale: its notice never comes.
    public const int GoalStaleDays = 30;

    /// The goal's one notice, two days after its date, if it has a company and hasn't asked before (`asked` holds `GoalKey`s), isn't stale, and
    /// you haven't already shared an interview at that company on or after the date. The days are counted in `zone`, this PC's by default.
    public static ShareNotice? GoalAsk(LocalProgress.GoalType? goal, DateTimeOffset now, HashSet<string> asked, List<LocalProgress.MyPost> posts,
        TimeZoneInfo? zone = null)
    {
        if (goal is not { Company: { Length: > 0 } company, Date: { } date } || GoalKey(goal) is not { } key || asked.Contains(key)) return null;
        zone ??= TimeZoneInfo.Local;
        var day = StartOfDay(date, zone);
        if (now < day.AddDays(DaysAfterGoal) || now > day.AddDays(GoalStaleDays)) return null;
        if (posts.Any(p => p.Experience.Company == company && IsOnOrAfter(p.Experience, day, zone))) return null;
        return new ShareNotice(new ShareNotice.KindType.Goal(date), company, null);
    }

    private static DateTimeOffset StartOfDay(DateTimeOffset date, TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.ConvertTime(date, zone);
        return new DateTimeOffset(local.Year, local.Month, local.Day, 0, 0, 0, local.Offset);
    }

    /// A post's interview date on or after a day; a post dated by month only counts from that month.
    public static bool IsOnOrAfter(Experience post, DateTimeOffset day, TimeZoneInfo zone)
    {
        if (post.Precision == "day") return StartOfDay(post.Date, zone) >= day;
        var p = TimeZoneInfo.ConvertTime(post.Date, zone);
        return (p.Year, p.Month).CompareTo((day.Year, day.Month)) >= 0;
    }

    /// Names the goal by its company and date: a new goal, or a new date, asks again.
    public static string? GoalKey(LocalProgress.GoalType goal) =>
        goal.Company is { } company && goal.Date is { } date ? $"{company}|{DayKey(date)}" : null;

    public static string DayKey(DateTimeOffset date) => date.ToLocalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// "2 Dec".
    public static string DayWords(DateTimeOffset date)
    {
        var local = date.ToLocalTime();
        return $"{local.Day} {local.ToString("MMM", CultureInfo.InvariantCulture)}";
    }
}

#if !OG_PURE
/// The notices, a toast stack at the bottom right of the page, the newest on top.
public sealed partial class ShareNoticeStack : UserControl
{
    private readonly AppModel app;
    private readonly StackPanel stack = new() { Spacing = 10, Width = 360 };

    public ShareNoticeStack(AppModel app)
    {
        this.app = app;
        HorizontalAlignment = HorizontalAlignment.Right;
        VerticalAlignment = VerticalAlignment.Bottom;
        // 20 points inside the page's panel.
        Margin = new Thickness(0, 0, 20, 20);
        IsTabStop = false;
        Content = stack;
        Render();
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.ShareNotices)) Render();
        });
    }

    private void Render()
    {
        var shown = stack.Children.OfType<ShareNoticeCard>().ToDictionary(c => c.Notice.Id);
        stack.Children.Clear();
        foreach (var notice in app.ShareNotices)
        {
            if (shown.TryGetValue(notice.Id, out var card)) { stack.Children.Add(card); continue; }
            var made = new ShareNoticeCard(app, notice) { Opacity = 0 };
            stack.Children.Add(made);
            // In from below, as the Mac's spring brings it.
            made.Loaded += (_, _) =>
            {
                Motion.Ease(made, TimeSpan.FromMilliseconds(250));
                made.Opacity = 1;
            };
        }
        Visibility = app.ShareNotices.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}

internal sealed partial class ShareNoticeCard : UserControl
{
    public ShareNotice Notice { get; }

    public ShareNoticeCard(AppModel app, ShareNotice notice)
    {
        Notice = notice;
        var symbol = notice.Kind switch
        {
            ShareNotice.KindType.Goal => "calendar.badge.checkmark",
            ShareNotice.KindType.Live => "bell",
            ShareNotice.KindType.Refused => "pencil",
            _ => "hand.thumbsup",
        };
        var tint = notice.Kind switch
        {
            ShareNotice.KindType.Refused => Palette.Warning,
            ShareNotice.KindType.Helpful => Palette.Positive,
            _ => Palette.AccentText,
        };
        var icon = Ui.Image(symbol, 15, tint);
        icon.FontWeight = FontWeights.Medium;
        icon.Width = 20;
        icon.VerticalAlignment = VerticalAlignment.Top;
        icon.Margin = new Thickness(0, 1, 0, 0);
        var words = new StackPanel { Spacing = 4 };
        var title = Ui.Text(notice.Title(app.CompanyName(notice.Company)), 13, Palette.Label, FontWeights.SemiBold);
        title.TextWrapping = TextWrapping.Wrap;
        words.Children.Add(title);
        if (notice.Message is { } message)
        {
            var line = Ui.Text(message, 12, Palette.Label2);
            line.TextWrapping = TextWrapping.Wrap;
            words.Children.Add(line);
        }
        if (notice.HasActions && Actions(app, notice) is { } actions)
        {
            actions.Margin = new Thickness(0, 6, 0, 0);
            words.Children.Add(actions);
        }
        var close = new IconButton("xmark", "Close", () => app.CloseShareNotice(notice), size: 22, iconSize: 10)
        {
            VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -3, -4, 0),
        };
        var row = new Grid { ColumnSpacing = 11 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        Grid.SetColumn(close, 2);
        row.Children.Add(icon);
        row.Children.Add(words);
        row.Children.Add(close);
        var card = new Border
        {
            Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(12), Background = Palette.Menu, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = row,
        };
        // The card's soft drop, drawn by the compositor under a shape of the card's size.
        var shadowHost = new Grid();
        var shadowShape = new Microsoft.UI.Xaml.Shapes.Rectangle { RadiusX = 12, RadiusY = 12, Fill = Palette.Menu };
        var layers = new Grid();
        layers.Children.Add(shadowHost);
        layers.Children.Add(shadowShape);
        layers.Children.Add(card);
        Motion.Shadow(shadowHost, shadowShape, () => Palette.DropShadow.Color, 16, 6);
        Content = layers;
        IsTabStop = false;
    }

    private static FrameworkElement? Actions(AppModel app, ShareNotice notice)
    {
        static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Small), kind, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
            };
            button.Click += (_, _) => action();
            return button;
        }
        return notice.Kind switch
        {
            ShareNotice.KindType.Goal => Ui.Row(8, Button("Share it", OpenGrindButton.Kind.Primary, () => app.ShareFromGoalNotice(notice)),
                Button("Not now", OpenGrindButton.Kind.Ghost, () => app.CloseShareNotice(notice))),
            ShareNotice.KindType.Refused => Ui.Row(8, Button("Edit", OpenGrindButton.Kind.Secondary, () => app.EditRefusedPost(notice))),
            _ => null,
        };
    }
}
#endif
