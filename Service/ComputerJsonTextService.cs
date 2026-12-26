namespace JSON.Service
{
  public static class ComputerJsonTextService
  {
    public static void SaveToJson(IEnumerable<IComputer>? computers, string filePath)
    {
      string json = System.Text.Json.JsonSerializer.Serialize(computers);
      File.WriteAllText(filePath, json);
    }
  }
}