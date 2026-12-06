using Mikailouu.Services.Anime;
using Mikailouu.Services.Interfaces;
using Mikailouu.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Velopack;
using Velopack.Sources;

namespace Mikailouu;

internal sealed class App : Application
{
    public override void Initialize()
    {
        DependencyInjection.Instance.BuildServiceProvider();
        AvaloniaXamlLoader.Load(this);
    }
    
    public void Reset()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop) return;
        
        Window? oldWindow = desktop.MainWindow;

        AnimeService.IsLoggedIn = false;
        DependencyInjection.Instance.Logout();
        
        desktop.MainWindow = new LoginWindow();
        desktop.MainWindow.Show();
        
        oldWindow?.Close();
        
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += OnUnhandledException;

        _ = PostInitialization();
    }

    private async Task PostInitialization()
    {
        BindingPlugins.DataValidators.RemoveAt(0);
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownRequested += OnShutdownRequested;
            
            desktop.MainWindow = new LoginWindow();

            await CheckForUpdates().ConfigureAwait(true);
        }
        
        DependencyInjection.Instance.ServiceProvider!.GetService<ITokenService>()?.Init();

        AppDomain.CurrentDomain.UnhandledException += (_, e) => Console.WriteLine(e.ExceptionObject);
        
        base.OnFrameworkInitializationCompleted();
    }

    private static async Task CheckForUpdates()
    {
        // Auto-update disabled: the original source pointed at the upstream Aniki releases.
        // Set your own GitHub repo URL below to re-enable updates for MIKAILOUU.
        const string updateRepoUrl = "";
        if (string.IsNullOrEmpty(updateRepoUrl))
            return;

        try
        {
            UpdateManager mgr = new(new GithubSource(updateRepoUrl, null, false));

            if (!mgr.IsInstalled)
                return;

            UpdateInfo? update = await mgr.CheckForUpdatesAsync().ConfigureAwait(true);
            if (update == null)
                return;

            var target = update.TargetFullRelease.Version;
            if (mgr.CurrentVersion is { } current && target <= current)
                return;

            await mgr.DownloadUpdatesAsync(update).ConfigureAwait(true);

            mgr.ApplyUpdatesAndRestart(update.TargetFullRelease);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Update check failed: {ex.Message}");
        }
    }
    
    private async void OnShutdownRequested(object? sender, ShutdownRequestedEventArgs e)
    {
        e.Cancel = true;
        
        try
        {
            await DependencyInjection.Instance.ServiceProvider!.GetRequiredService<ISaveService>().SaveAllCaches().ConfigureAwait(true);

            if (sender is not IClassicDesktopStyleApplicationLifetime lifetime) return;
            lifetime.ShutdownRequested -= OnShutdownRequested;
            lifetime.Shutdown();
        }
        catch
        {
            // ignored
        }
    }
    
    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Console.WriteLine(e.Exception);

        e.Handled = true;
    }
}