using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class ServerVersion
{
    [JsonPropertyName("major")]
    public int Major { get; set;} 
    [JsonPropertyName("minor")]
    public int Minor { get; set;}
    [JsonPropertyName("patch")]
    public int Patch { get; set;} 
    [JsonPropertyName("preRelease")]
    public string? PreRelease { get; set;} 
}
