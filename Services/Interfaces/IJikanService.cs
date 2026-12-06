namespace Mikailouu.Services.Interfaces;

internal interface IJikanService
{
    Task<string?> GetAnimeTrailerUrlAsync(int malId);
}
