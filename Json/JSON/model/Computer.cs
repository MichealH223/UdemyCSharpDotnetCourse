using System.Text.Json.Serialization;

namespace JSON.Model
{
  public class Computer : IComputer
  {
     [JsonPropertyName("computer_id")]
    public int ComputerId { get; set; }
    [JsonPropertyName("motherboard")]
    public string Motherboard { get; set; } = string.Empty;
    [JsonPropertyName("has_wifi")]
    public bool HasWifi { get; set; }
    [JsonPropertyName("has_lte")]
    public bool hasLTE { get; set; }
    [JsonPropertyName("release_date")]
    public DateTime? releaseDate { get; set; }
    [JsonPropertyName("video_card")]
    public string videoCard { get; set; } = string.Empty;
    [JsonPropertyName("cpu_cores")]
    public int CpuCores { get; set; }
    [JsonPropertyName("price")]
    public float Price { get; set; }
  
  }
}