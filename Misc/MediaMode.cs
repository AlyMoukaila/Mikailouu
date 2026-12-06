using Avalonia.Data.Converters;

namespace Mikailouu.Misc;

internal enum MediaKind { Anime, Manga }

internal sealed partial class MediaMode : ObservableObject
{
    public static MediaMode Instance { get; } = new();

    [ObservableProperty] public partial MediaKind Kind { get; set; }

    public bool IsManga => Kind == MediaKind.Manga;
    public bool IsAnime => Kind == MediaKind.Anime;
    public string Noun => IsManga ? "Manga" : "Animé";
    public string NounLower => IsManga ? "manga" : "animé";
    public string EmptyHint => IsManga
        ? "Choisissez un titre dans Parcourir, Explorer ou votre bibliothèque pour l’ouvrir ici."
        : "Choisissez un titre dans Parcourir, votre bibliothèque ou le calendrier pour l’ouvrir ici.";
    public string Watching => IsManga ? "En lecture" : "En cours";
    public string PlanTo => IsManga ? "À lire" : "À voir";
    public string Watched => IsManga ? "Lu" : "Vu";
    public string Units => IsManga ? "chapitres" : "épisodes";
    public string UnitsLabel => IsManga ? "CHAPITRES" : "ÉPISODES";
    public string UnitsShort => IsManga ? "ch" : "ép.";
    public string Go => IsManga ? "Lire !" : "Regarder !";
    public string Creator => IsManga ? "Auteur" : "Studio";
    public string Ongoing => IsManga ? "En publication" : "En diffusion";
    public string TopSection => IsManga ? "Top mangas" : "Populaires cette saison";
    public string SecondSection => IsManga ? "Top manhwa" : "À venir";
    public string HeroBadge => IsManga ? "À LA UNE" : "EN DIFFUSION";

    public static readonly IValueConverter UnitCount = new FuncValueConverter<int?, string>(n =>
        n > 0 ? $"{n} {Instance.Units}" : Instance.Ongoing);
    public static readonly IValueConverter UnitCountShort = new FuncValueConverter<int?, string>(n =>
        n > 0 ? $"{n} {Instance.UnitsShort}" : Instance.Ongoing);
    public static readonly IValueConverter TotalText = new FuncValueConverter<int?, string>(n =>
        n > 0 ? $"Total : {n}" : $"Total : ? ({Instance.Ongoing.ToLowerInvariant()})");
    public static readonly IValueConverter OfTotal = new FuncValueConverter<int?, string>(n =>
        n > 0 ? $"/ {n} {Instance.Units}" : $"{Instance.Units} pour le moment");

    public static readonly IValueConverter StatusText = new FuncValueConverter<object?, string>(v =>
        (v is AnimeStatusTranslated t ? t.TranslatedToAnimeStatus() : v as AnimeStatus?) switch
    {
        AnimeStatus.Watching => Instance.Watching,
        AnimeStatus.PlanToWatch => Instance.PlanTo,
        AnimeStatus.OnHold => "En pause",
        AnimeStatus.Completed => "Terminé",
        AnimeStatus.Dropped => "Abandonné",
        null or AnimeStatus.None => "",
        { } s => s.ToString()
    });

    partial void OnKindChanged(MediaKind value) => OnPropertyChanged(string.Empty);
}
