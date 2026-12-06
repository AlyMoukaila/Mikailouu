namespace Mikailouu.Misc;

internal sealed record UserListStatusChangedMessage(int AnimeId, AnimeStatus? Status, MediaKind Kind);
