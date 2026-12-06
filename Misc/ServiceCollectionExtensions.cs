using Mikailouu.Services.Anime;
using Mikailouu.Services.Anime.Providers;
using Mikailouu.Services.Auth;
using Mikailouu.Services.Auth.Providers;
using Mikailouu.Services.Interfaces;
using Mikailouu.Services.Save;
using Mikailouu.Services.Parser;

namespace Mikailouu.Misc;

internal static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection.AddSingleton<ILoginService, LoginService>();
        collection.AddSingleton<IAbsoluteEpisodeParser, AbsoluteEpisodeParser>();
        collection.AddSingleton<IAnimeNameParser, AnimeNameParser>();
        collection.AddSingleton<ICalendarService, CalendarService>();
        collection.AddSingleton<EpisodeNotifier>();
        collection.AddSingleton<IDiscordService, DiscordService>();
        collection.AddSingleton<IAnimeService, AnimeService>();
        collection.AddSingleton<INyaaService, NyaaService>();
        collection.AddSingleton<ISaveService, SaveService>();
        collection.AddSingleton<ITokenService, TokenService>();
        collection.AddSingleton<IAniDbScraperService, HiAnimeScraperService>();
        collection.AddSingleton<IVideoPlayerService, VideoPlayerService>();
        collection.AddSingleton<ITorrentDownloadService, TorrentDownloadService>();
        collection.AddSingleton<MangaDexService>();

        collection.AddSingleton<IJikanService, TenraiService>();
        collection.AddSingleton<AnilistService>();
        collection.AddSingleton<MalService>();
        
        collection.AddSingleton<ILoginProvider, AnilistLoginProvider>();
        collection.AddSingleton<ILoginProvider, MalLoginProvider>();

        collection.AddSingleton<LoginViewModel>();
        collection.AddSingleton<MainViewModel>();
        collection.AddSingleton<AnimeDetailsViewModel>();
        collection.AddSingleton<UserAnimeListViewModel>();
        collection.AddSingleton<CalendarViewModel>();
        collection.AddSingleton<ConfirmEpisodeViewModel>();
        collection.AddSingleton<SettingsViewModel>();
        collection.AddSingleton<StatsViewModel>();
        collection.AddSingleton<TorrentSearchViewModel>();
        collection.AddSingleton<ReadViewModel>();
        collection.AddSingleton<ExploreViewModel>();
        collection.AddSingleton<WatchAnimeViewModel>();
        collection.AddSingleton<AnimeBrowseViewModel>();
        collection.AddSingleton<DownloadedViewModel>();
        collection.AddSingleton<OnlineViewModel>();
    }
}