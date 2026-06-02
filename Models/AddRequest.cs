using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class AddRequest
{
    [JsonPropertyName("_maCn")]
    public string RequestType { get; } = "AddRequest";

    [JsonPropertyName("clientVersion")]
    public ClientVersion ClVersion { get; } = new ClientVersion();

    [JsonPropertyName("className")]
    public required string ClassName { get; set; }

    [JsonPropertyName("fields")]
    public required string Fields { get; set; } = "*";

    [JsonPropertyName("object")]
    public required dynamic NewObject { get; set; }

}
