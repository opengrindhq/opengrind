using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class ReviewRegressionsTests : IDisposable
{
    private readonly string tempDir;

    public ReviewRegressionsTests()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-review-reg-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private sealed class MultilineSheet : UserControl, ISheetView
    {
        public TextBox Box { get; } = new() { AcceptsReturn = true };
        public int ConfirmCount { get; private set; }
        public int CancelCount { get; private set; }

        public MultilineSheet() => Content = Box;
        public void Cancel() => CancelCount++;
        public void Confirm() => ConfirmCount++;
        public void Opened() => Box.Focus();
    }

    [Fact]
    public void SheetDialog_DoesNotSwallowEnterInMultilineTextBoxOrCtrlEnter()
    {
        HeadlessFixture.OnUi(() =>
        {
            var host = new Grid();
            var window = HeadlessFixture.Mount(host, width: 900, height: 600);
            try
            {
                var dialog = new SheetDialog(host);
                var sheet = new MultilineSheet();
                dialog.Present(sheet);
                dialog.Show();
                Dispatcher.UIThread.RunJobs();

                // Enter inside AcceptsReturn TextBox must NOT trigger sheet Confirm()
                sheet.Box.RaiseEvent(new KeyEventArgs
                {
                    RoutedEvent = InputElement.KeyDownEvent,
                    Key = Key.Enter,
                    KeyModifiers = KeyModifiers.None,
                    Source = sheet.Box,
                });
                Assert.Equal(0, sheet.ConfirmCount);

                // Ctrl+Enter must NOT trigger sheet Confirm() either
                sheet.Box.RaiseEvent(new KeyEventArgs
                {
                    RoutedEvent = InputElement.KeyDownEvent,
                    Key = Key.Enter,
                    KeyModifiers = KeyModifiers.Control,
                    Source = sheet.Box,
                });
                Assert.Equal(0, sheet.ConfirmCount);

                // Escape still cancels
                sheet.Box.RaiseEvent(new KeyEventArgs
                {
                    RoutedEvent = InputElement.KeyDownEvent,
                    Key = Key.Escape,
                    Source = sheet.Box,
                });
                Assert.Equal(1, sheet.CancelCount);
                dialog.Hide();
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void WindowChrome_RecognizesExpandedInteractiveControlTypes()
    {
        HeadlessFixture.OnUi(() =>
        {
            var root = new StackPanel();
            var toggle = new ToggleSwitch();
            var combo = new ComboBox();
            var selectable = new SelectableTextBlock { Text = "copyable" };
            var check = new CheckBox();
            root.Children.Add(toggle);
            root.Children.Add(combo);
            root.Children.Add(selectable);
            root.Children.Add(check);

            var window = HeadlessFixture.Mount(root, width: 800, height: 400);
            try
            {
                var chrome = new WindowChrome(window, root, () => [], () => 0, forceCsd: true);
                Assert.True(chrome.IsInsideInteractive(toggle));
                Assert.True(chrome.IsInsideInteractive(combo));
                Assert.True(chrome.IsInsideInteractive(selectable));
                Assert.True(chrome.IsInsideInteractive(check));
                Assert.False(chrome.IsInDragRegion(new Point(20, 20), toggle));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void RootView_DimDoesNotClobberSearchAndShowCaptionButtonsSkipsDuplicateChrome()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var root = new RootView(app);
            var window = HeadlessFixture.Mount(root, width: 1400, height: 900);
            try
            {
                // Dim(true) must leave SearchBox intact
                app.OpenSearch();
                Dispatcher.UIThread.RunJobs();
                root.Dim(true);
                Dispatcher.UIThread.RunJobs();
                Assert.NotNull(root.GetVisualDescendants().OfType<SearchBox>().FirstOrDefault());
                root.Dim(false);
                app.CloseSearch();

                // When real CSD chrome is already set, ShowCaptionButtons(true) must not add a duplicate StandIn
                var realStrip = new StackPanel { Tag = CaptionArea.CaptionChromeTag };
                root.SetCaptionChrome(realStrip);
                Assert.True(root.HasCaptionChrome);
                root.ShowCaptionButtons(true);
                var chromeTagged = root.GetVisualDescendants().OfType<Control>().Count(c => Equals(c.Tag, CaptionArea.CaptionChromeTag));
                Assert.Equal(1, chromeTagged);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void Symbols_PlusMinusTrayAndTapHandMapToDistinctVerifiedGlyphs()
    {
        Assert.NotEqual(Symbols.Glyph("plusminus"), Symbols.Glyph("pencil"));
        Assert.Equal("\uE00B", Symbols.Glyph("plusminus"));
        Assert.Equal("\uF514", Symbols.Glyph("tray"));
        Assert.Equal("\uEC8B", Symbols.Glyph("hand.point.up.left.fill"));
    }

    [Fact]
    public void AppModel_HeldUpdateAddressLeavesCanUpdateFalseBeforeM5()
    {
        var app = TestCatalog.CreateAppWithCatalog(tempDir);
        Assert.False(app.Updater.CanUpdate);
    }
}
