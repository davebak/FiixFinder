using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixMetrics;

public record class MeterReading
{
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Id { get; set; }

    [JsonPropertyName("intWorkOrderID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? WorkOrderId { get; set; }

    [JsonPropertyName("intSubmittedByUserID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SubmittedByUserID { get; set; }

    [JsonPropertyName("intMeterReadingUnitsID")]
    public required int MeterReadingUnitsID { get; set; }

    [JsonPropertyName("dblMeterReading")]
    public required double MeterReadingValue { get; set; }

    [JsonPropertyName("intAssetID")]
    public required int AssetID { get; set; }

    [JsonPropertyName("dtmDateSubmitted")]
    public required long DateSubmitted { get; set; }

    [JsonPropertyName("intUpdated")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    
    public int? Updated { get; set; }

    [JsonPropertyName("className")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    
    public string? ClassName { get; set; }
}
