using System.Collections.ObjectModel;

namespace Mikailouu.Services.Interfaces;

internal interface ITorrentDownloadService
{
    ObservableCollection<TorrentDownload> Downloads { get; }
    Task StartAsync(string torrentUrl, string saveFolder);
    Task CancelAsync(TorrentDownload download);
    Task TogglePauseAsync(TorrentDownload download);
}
