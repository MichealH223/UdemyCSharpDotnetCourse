public interface IComputer
{
  int ComputerId { get; set; }
  string Motherboard { get; set; }
  bool HasWifi { get; set; }
  bool hasLTE { get; set; } 
  DateTime? releaseDate { get; set; }
  string videoCard { get; set; }
  int CpuCores { get; set; }
  float Price { get; set; }
}