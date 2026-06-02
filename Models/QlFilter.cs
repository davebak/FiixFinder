using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class QlFilter
{
    [JsonPropertyName("ql")]
    
    public required string Ql { get; set;}

    [JsonPropertyName("parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int[]? Parameters { get; set;}
}
