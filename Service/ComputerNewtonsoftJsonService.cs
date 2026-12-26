namespace JSON.Service
{
  public static class ComputerNewtonsoftJsonService
  {
 
    private static readonly Newtonsoft.Json.JsonSerializerSettings settings = new Newtonsoft.Json.JsonSerializerSettings
    {
      ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
    };

    public static void SaveNewtonsoftToJson(IEnumerable<IComputer>? computers, string filePath)
    {
      string json = Newtonsoft.Json.JsonConvert.SerializeObject(computers, settings);
      File.WriteAllText(filePath, json);
    }
    
  }
}