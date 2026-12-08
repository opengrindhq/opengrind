// Ported in full, as code-built controls. The reference is the figure page in WebView2, as the expanded figure shows it.
#if !OG_PURE
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// What a design's section shows: your board, the question's reference figure, or both behind a "Yours | Reference" toggle.
public enum DesignBoardSides { Yours, Reference, Both }

public static class DesignBoardSidesWords
{
    /// null when there is neither: the top is then laid out as a coding report's.
    public static DesignBoardSides? Of(bool board, bool reference) => (board, reference) switch
    {
        (true, true) => DesignBoardSides.Both,
        (true, false) => DesignBoardSides.Yours,
        (false, true) => DesignBoardSides.Reference,
        _ => null,
    };

    /// The block's name: "Your design" (or "Your classes" for Build) for your board, "Reference" for the reference alone.
    public static string Title(DesignBoardPairSide shown, bool build) =>
        shown == DesignBoardPairSide.Reference ? "Reference" : build ? "Your classes" : "Your design";
}

/// Which picture the pair shows (the Mac's `DesignBoardPair.Side`).
public enum DesignBoardPairSide { Yours, Reference }

/// The frame's sums, tested without a window.
public sealed partial class DesignBoardPair
{
    /// The tallest a picture's frame is, its margin included: a wide page doesn't blow a board up into a screenful.
    public const double MaxHeight = 360;

    /// A figure's height over its width, from its SVG's `viewBox`; null when it has none.
    public static double? Aspect(string svg)
    {
        var match = System.Text.RegularExpressions.Regex.Match(svg, @"viewBox\s*=\s*[""']([^""']+)[""']");
        if (!match.Success) return null;
        var numbers = match.Groups[1].Value.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries)
            .Select(n => double.TryParse(n, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : (double?)null)
            .ToList();
        if (numbers.Count != 4 || numbers.Any(n => n is null) || numbers[2] <= 0 || numbers[3] <= 0) return null;
        return numbers[3]!.Value / numbers[2]!.Value;
    }

    /// The reference's frame at this width: the figure's own shape, its margin added, never more than `MaxHeight`.
    public static double ReferenceHeight(double width, double? aspect) =>
        aspect is not { } a || width <= 0 ? MaxHeight : Math.Min(MaxHeight, (width - 24) * a + 24);
}

#if !OG_PURE
/// A Design or Build interview's board across its report, under the verdict, the radar and where to focus: your final board, and when the
/// question's chapter has the reference figure (`ReferenceFigure`), a "Yours | Reference" toggle beside the name to see it instead. With no board
/// of yours the reference stands alone, labelled Reference. Each picture's frame is as tall as the picture at the page's width, never more than
/// `DesignBoardPair.MaxHeight`. A click on the reference opens it larger (`expand`).
///
///     new DesignBoardPair(document.BoardImage, svg, build: document.Format == SessionFormat.Build, expand: figure => …)
public sealed partial class DesignBoardPair : UserControl
{
    private readonly byte[]? board;
    private readonly string? reference;
    private readonly bool build;
    private readonly Action<ExpandedFigure> expand;
    private readonly ContentPresenter picture = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter label = new() { VerticalAlignment = VerticalAlignment.Center };
    private DesignBoardPairSide shown = DesignBoardPairSide.Yours;

    public DesignBoardPair(byte[]? board, string? reference, bool build = false, Action<ExpandedFigure>? expand = null)
    {
        this.board = board;
        this.reference = reference;
        this.build = build;
        this.expand = expand ?? (_ => { });
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        if (DesignBoardSidesWords.Of(board is not null, reference is not null) is not { } sides)
        {
            Visibility = Visibility.Collapsed;
            return;
        }
        if (sides == DesignBoardSides.Reference) shown = DesignBoardPairSide.Reference;
        var head = new Grid { ColumnSpacing = 14, HorizontalAlignment = HorizontalAlignment.Left };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(label);
        if (sides == DesignBoardSides.Both)
        {
            var track = new ChoiceTrack(
                [DesignBoardPairSide.Yours, DesignBoardPairSide.Reference], shown, value => Show((DesignBoardPairSide)value),
                value => (DesignBoardPairSide)value == DesignBoardPairSide.Yours ? "Yours" : "Reference", compact: true);
            track.Help("Your board at the end, or the reference design from the question's solution");
            Grid.SetColumn(track, 1);
            head.Children.Add(track);
        }
        Content = Ui.Column(10, head, picture);
        Show(shown);
    }

    private void Show(DesignBoardPairSide side)
    {
        shown = side;
        label.Content = new SectionLabel(DesignBoardSidesWords.Title(side, build));
        if (side == DesignBoardPairSide.Yours && board is not null)
            picture.Content = new BoardPicture(board, build ? "Your classes at the end" : "Your design at the end", maxHeight: DesignBoardPair.MaxHeight, fills: true);
        else if (reference is { } svg)
            picture.Content = ReferenceView(svg);
    }

    private FrameworkElement ReferenceView(string svg)
    {
        var page = new SystemDesignPageView(SystemDesignChapter.FigurePage(svg)) { IsHitTestVisible = false };
        var aspect = DesignBoardPair.Aspect(svg);
        var card = new Border
        {
            Height = DesignBoardPair.MaxHeight, CornerRadius = new CornerRadius(10), Background = Palette.Raised, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = page,
        };
        // The page is a picture here: the report's scroll and a click to open it larger go past it.
        card.SizeChanged += (_, e) =>
        {
            var height = DesignBoardPair.ReferenceHeight(e.NewSize.Width, aspect);
            if (Math.Abs(card.Height - height) > 0.5) card.Height = height;
        };
        var button = new PlainButton { Content = card, HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => expand(new ExpandedFigure(svg, "Reference design"));
        button.Help("Open the reference larger");
        AutomationProperties.SetName(button, "The reference design");
        return button;
    }
}
#endif
