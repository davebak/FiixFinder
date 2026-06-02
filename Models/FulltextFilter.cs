using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class FulltextFilter
{
    [JsonPropertyName("fields")]
    public required string Fields { get; set;}

    [JsonPropertyName("fullText")]
    public required string FullText { get; set;}

}
