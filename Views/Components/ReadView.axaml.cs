using System.ComponentModel;
using System.Diagnostics;
using Mikailouu.Services.Anime;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform;

namespace Mikailouu.Views;

internal sealed partial class ReadView : UserControl
{
    private const string ReaderProtectionScript = """
        (() => {
            const adPattern = /(^|[\s_-])(ad|ads|advert|advertisement|sponsor|popunder|popup)([\s_-]|$)/i;
            const adHosts = [
                'doubleclick.net', 'googlesyndication.com', 'googleadservices.com',
                'adnxs.com', 'adform.net', 'taboola.com', 'outbrain.com',
                'popads.net', 'popcash.net', 'exoclick.com'
            ];
            const hideAds = () => {
                document.querySelectorAll('[id], [class], [data-ad]').forEach(element => {
                    const label = `${element.id || ''} ${typeof element.className === 'string' ? element.className : ''} ${element.getAttribute('data-ad') || ''}`;
                    let isAd = adPattern.test(label);
                    if (element instanceof HTMLIFrameElement && element.src) {
                        try {
                            const host = new URL(element.src).hostname;
                            isAd ||= adHosts.some(adHost => host === adHost || host.endsWith(`.${adHost}`));
                        } catch {}
                    }
                    if (isAd) element.style.setProperty('display', 'none', 'important');
                });
            };
            const sameSite = value => {
                try {
                    const target = new URL(value, location.href);
                    return target.protocol === 'https:' && target.hostname === location.hostname;
                } catch {
                    return false;
                }
            };
            window.open = () => null;
            document.addEventListener('click', event => {
                const link = event.target instanceof Element ? event.target.closest('a[href]') : null;
                if (link && !sameSite(link.href)) {
                    event.preventDefault();
                    event.stopImmediatePropagation();
                }
            }, true);
            hideAds();
            new MutationObserver(hideAds).observe(document.documentElement, { childList: true, subtree: true });
        })();
        """;

    private TopLevel? _topLevel;
    private NativeWebView? _web;
    private string? _readerHost;

    public ReadView()
    {
        InitializeComponent();
        PagesScroller.ScrollChanged += (_, _) => UpdateCurrentPage();
    }

    private List<double> PageTops()
    {
        List<double> tops = [];
        for (int i = 0; i < PagesItems.ItemCount; i++)
        {
            if (PagesItems.ContainerFromIndex(i)?.TranslatePoint(default, PagesPanel) is not { } p) break;
            tops.Add(p.Y);
        }
        return tops;
    }

    private void UpdateCurrentPage()
    {
        if (DataContext is not ReadViewModel vm) return;
        double line = PagesScroller.Offset.Y + PagesScroller.Viewport.Height / 3;
        vm.CurrentPage = Math.Max(1, PageTops().FindLastIndex(t => t <= line) + 1);

        double scrollable = PagesScroller.Extent.Height - PagesScroller.Viewport.Height;
        ChapterProgress.Value = scrollable > 0 ? PagesScroller.Offset.Y / scrollable : 0;

        if (vm.Pages.Count > 1 && vm.CurrentPage == vm.Pages.Count && AnimeService.IsLoggedIn)
            _ = TipService.Show("reader-next-marks-read", "Going to the next chapter (▶ or the button below) also marks this one as read on your list.", NextChapterButton);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (DataContext is ReadViewModel vm)
        {
            vm.PropertyChanged += OnViewModelChanged;
            UpdateWebReader(vm);
        }
        _topLevel = TopLevel.GetTopLevel(this);
        _topLevel?.AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        if (DataContext is ReadViewModel vm) vm.PropertyChanged -= OnViewModelChanged;
        _topLevel?.RemoveHandler(KeyDownEvent, OnKeyDown);
        _topLevel = null;
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ReadViewModel.Pages))
        {
            PagesScroller.Offset = default;
            _ = TipService.Show("reader-keys", "Use the ← and → arrow keys to flip pages, and F for fullscreen.", PageIndicatorText);
        }
        if (e.PropertyName == nameof(ReadViewModel.IsFullscreen) && sender is ReadViewModel { IsFullscreen: true })
            _ = TipService.Show("reader-fullscreen", "Press Esc to leave fullscreen. The toolbar fades out; hover the top-right corner to bring it back.", FullscreenButton);
        if (e.PropertyName == nameof(ReadViewModel.SelectedChapter) && sender is ReadViewModel vm)
            UpdateWebReader(vm);
    }

    private void UpdateWebReader(ReadViewModel vm)
    {
        if (!vm.ShowWebReader || vm.SelectedChapter?.ExternalUrl is not { } url)
        {
            WebHost.IsVisible = false;
            return;
        }

        if (_web == null)
        {
            _web = new NativeWebView();
            _web.EnvironmentRequested += (_, args) =>
            {
                if (args is WindowsWebView2EnvironmentRequestedEventArgs webView2)
                    webView2.UserDataFolder = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mikailouu", "WebView");
            };
            _web.NewWindowRequested += (_, args) => args.Handled = true;
            _web.NavigationStarted += OnReaderNavigationStarted;
            _web.NavigationCompleted += OnReaderNavigationCompleted;
            WebHost.Children.Add(_web);
        }

        Uri readerUri = new(url);
        _readerHost = readerUri.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase)
            ? readerUri.Host[4..]
            : readerUri.Host;
        WebHost.IsVisible = true;
        _web.Navigate(readerUri);
    }

    private void OnReaderNavigationStarted(object? sender, WebViewNavigationStartingEventArgs args)
    {
        if (args.Request is not { } target ||
            target.Scheme != Uri.UriSchemeHttps ||
            !IsAllowedReaderHost(target.Host))
        {
            args.Cancel = true;
        }
    }

    private void OnReaderNavigationCompleted(object? sender, WebViewNavigationCompletedEventArgs args)
    {
        if (_web == null) return;

        Task<string?> scriptTask = _web.InvokeScript(ReaderProtectionScript);
        _ = scriptTask.ContinueWith(task =>
        {
            if (task.Exception is { } exception)
                Debug.WriteLine($"Failed to apply reader ad and navigation protection: {exception}");
        }, TaskScheduler.Default);
    }

    private bool IsAllowedReaderHost(string host)
    {
        if (_readerHost == null) return false;

        return host.Equals(_readerHost, StringComparison.OrdinalIgnoreCase) ||
               host.EndsWith($".{_readerHost}", StringComparison.OrdinalIgnoreCase);
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not ReadViewModel { Manga: not null } vm || e.Source is TextBox) return;

        switch (e.Key)
        {
            case Key.Right: TurnPage(vm, +1); break;
            case Key.Left: TurnPage(vm, -1); break;
            case Key.F or Key.F11: vm.ToggleFullscreenCommand.Execute(null); break;
            case Key.Escape when vm.IsFullscreen: vm.IsFullscreen = false; break;
            default: return;
        }
        e.Handled = true;
    }

    private void TurnPage(ReadViewModel vm, int direction)
    {
        List<double> tops = PageTops();
        if (tops.Count == 0)
        {
            (direction > 0 ? vm.SkipChapterCommand : vm.PreviousChapterCommand).Execute(null);
            return;
        }

        double y = PagesScroller.Offset.Y;
        int current = tops.FindLastIndex(t => t <= y + 2);
        int target = direction > 0 ? current + 1
            : current >= 0 && y > tops[current] + 2 ? current
            : current - 1;

        if (target >= tops.Count)
        {
            double bottom = PagesScroller.Extent.Height - PagesScroller.Viewport.Height;
            if (y < bottom - 2) PagesScroller.Offset = new Vector(PagesScroller.Offset.X, bottom);
            else vm.NextChapterCommand.Execute(null);
            return;
        }
        if (target < 0)
        {
            vm.PreviousChapterCommand.Execute(null);
            return;
        }
        PagesScroller.Offset = new Vector(PagesScroller.Offset.X, tops[target]);
    }
}
