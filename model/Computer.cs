namespace JSON.Model
{
  public class Computer : IComputer
  {
    public int ComputerId { get; set; }
    public string Motherboard { get; set; } = string.Empty;
    public bool HasWifi { get; set; }
    public bool hasLTE { get; set; }
    public DateTime? releaseDate { get; set; }
    public string videoCard { get; set; } = string.Empty;
  }
}