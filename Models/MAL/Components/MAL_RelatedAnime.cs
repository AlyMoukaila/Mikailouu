using System.Text.Json.Serialization;

namespace Mikailouu.Models.MAL.Components;

internal sealed class MAL_RelatedAnime
{
    [JsonPropertyName("node")]
    public MAL_Anime? Node { get; set; }

    [JsonPropertyName("relation_type")]
    public required string RelationType { get; set; }
}