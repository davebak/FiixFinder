using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class FindRequest
{
    [JsonPropertyName("_maCn")]
    public string RequestType { get; } = "FindRequest";

    [JsonPropertyName("clientVersion")]
    public ClientVersion ClVersion { get; } = new ClientVersion();

    [JsonPropertyName("className")]
    public required string ClassName { get; set; }

    [JsonPropertyName("fields")]
    public required string Fields { get; set; } = "*";
    [JsonPropertyName("filters")]
    public List<dynamic>? Filters { get; set; }

}
