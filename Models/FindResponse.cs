using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class FindResponse
{
    [JsonPropertyName("_maCn")]
    public string ResponseType { get; } = "FindResponse";

    [JsonPropertyName("serverVersion")]
    public ServerVersion? SrVersion { get; set; }
    [JsonPropertyName("objects")]
    public List<dynamic>? Objects { get; set; }
    [JsonPropertyName("totalObjects")]
    public int? TotalObjects { get; set; }

}
