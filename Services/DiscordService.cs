using Mikailouu.Services.Interfaces;
using DiscordRPC;
using DiscordRPC.Logging;

namespace Mikailouu.Services;

internal sealed class DiscordService : IDiscordService, IDisposable
{
    private const string CLIENT_ID = "1371263147792535592"; 
    private DiscordRpcClient? _client;

    public bool IsEnabled { get; private set; } = true;

    public DiscordService(ISaveService saveService)
    {
        SettingsConfig? config = saveService.GetSettingsConfig();
        if (config != null)
        {
            IsEnabled = config.EnableDiscordPresence;
        }

        if (IsEnabled)
        {
            InitializeClient();
        }
    }

    public void SetEnabled(bool enabled)
    {
        IsEnabled = enabled;
        if (!enabled)
        {
            Reset();
        }
    }

    private void InitializeClient()
    {
        try 
        {
            _client = new DiscordRpcClient(CLIENT_ID);

            _client.Logger = new ConsoleLogger { Level = LogLevel.Warning };

            _client.OnReady += (_, e) => 
            {
                Console.WriteLine($"Discord RPC Ready. Connected to user: {e.User.Username}");
            };

            _client.OnError += (_, e) =>
            {
                Console.WriteLine($"Discord RPC Error: {e.Code} - {e.Message}");
            };
            
            _client.OnConnectionFailed += (_, e) =>
            {
                Console.WriteLine($"Discord RPC Connection Failed: {e}");
            };

            _client.Initialize();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to initialize Discord RPC: {ex.Message}");
        }
    }

    public void SetPresenceEpisode(string animeTitle, int episodeNumber)
    {
        if (!IsEnabled) return;

        if (_client == null || _client.IsDisposed)
        {
            InitializeClient();
        }

        Assets assets = new()
        {
            LargeImageKey = "mikailouu_logo",
            LargeImageText = "MIKAILOUU Player"
        };

        _client?.SetPresence(new RichPresence
        {
            Details = $"Watching: {animeTitle}",
            State = $"Episode {episodeNumber}",
            Timestamps = Timestamps.Now,
            Assets = assets,
            Buttons =
            [
                new() { Label = "Get Mikailouu", Url = "https://github.com/TrueTheos/Mikailouu" }
            ]
        });
    }

    public void Reset()
    {
        _client?.ClearPresence();
    }

    public void Dispose()
    {
        _client?.Dispose();
    }
}