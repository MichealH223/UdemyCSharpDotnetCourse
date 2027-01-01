namespace cSharpIntermediate.Models
{
  public class Computer
  {
    public int ComputerId {get; set;}
    public string Motherboard { get; set; } = ""; //here you are getting and setting to the private field motherboard  
    public int CPUCores { get; set; }
    public bool HasWifi { get; set; }
    public bool HasLTE { get; set; }
    public DateTime ReleaseDate { get; set; }
    public decimal Price { get; set; }  
    public string VideoCard { get; set; } = ""; //string are nullable by defaualt
}
}