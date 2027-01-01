using System.Data;
using cSharpIntermediate.Data;
using cSharpIntermediate.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace cSharpIntermediate
{

  internal class Program
  {
    static void Main(string[] args)
    {
      IConfiguration config = new ConfigurationBuilder()
      .AddJsonFile("appsettings.json")
      .Build();

      DataContextDapper dapper = new DataContextDapper(config);
      DataContextEF entityFramework = new DataContextEF(config);

      DateTime currentDateAndTime = dapper.LoadSingleDataRow<DateTime>("SELECT GETDATE()");

      Computer computer = new Computer
      {
        Motherboard = "ASUS ROG STRIX B550-F GAMING 2027",
        CPUCores = 8,
        HasLTE = true,
        HasWifi = false,
        ReleaseDate = DateTime.Now,
        Price = 299.99m,
        VideoCard = "NVIDIA GeForce RTX 3080"
      };
      computer.Price = 2999.99m;

      entityFramework.Add(computer);
      entityFramework.SaveChanges();


      Console.WriteLine($"Motherboard: {computer.Motherboard}");
      Console.WriteLine($"CPU: {computer.CPUCores}");
      Console.WriteLine($"Has Wifi: {computer.HasWifi}");
      Console.WriteLine($"Has LTE: {computer.HasLTE}");
      Console.WriteLine($"Release Date: {computer.ReleaseDate}");
      Console.WriteLine($"Price: ${computer.Price:F2}");
      Console.WriteLine($"Video Card: {computer.VideoCard}");

      string sql = @"INSERT INTO DotNetCourseDB.TutorialsAppScheema.Computer (Motherboard, CPUCores, HasWifi, HasLTE, ReleaseDate, Price, VideoCard)
                     VALUES ('" + computer.Motherboard
                     + "', '" + computer.CPUCores
                     + "', '" + computer.HasWifi
                     + "', '" + computer.HasLTE
                     + "', '" + computer.ReleaseDate
                     + "', '" + computer.Price
                     + "', '" + computer.VideoCard + "')";

      Console.WriteLine(sql);
      dapper.ExecuteSqlQuery(sql);
      Console.WriteLine("Computer inserted into the database successfully.");

      string sqlSelect = "SELECT ComputerId,Motherboard, CPUCores, HasWifi, HasLTE, ReleaseDate, Price, VideoCard FROM DotNetCourseDB.TutorialsAppScheema.Computer";
      IEnumerable<Computer> computers = dapper.LoadData<Computer>(sqlSelect);
      Console.WriteLine("'ComputerId','Motherboard', 'CPUCores', 'HasWifi', 'HasLTE', 'ReleaseDate', 'Price', 'VideoCard'");

      foreach (Computer singleComputer in computers)
      {
        Console.WriteLine(
                       "'" + singleComputer.ComputerId
                    +  "'" + singleComputer.Motherboard
                     + "', '" + singleComputer.CPUCores
                     + "', '" + singleComputer.HasWifi
                     + "', '" + singleComputer.HasLTE
                     + "', '" + singleComputer.ReleaseDate
                     + "', '" + singleComputer.Price
                     + "', '" + singleComputer.VideoCard + "'");
      }
      IEnumerable<Computer> computerEF = entityFramework.Computer.ToList<Computer>();

      if (computerEF != null)
      {

        Console.WriteLine("Response data using EF");
        Console.WriteLine(" 'ComputerId','Motherboard', 'CPUCores', 'HasWifi', 'HasLTE', 'ReleaseDate', 'Price', 'VideoCard'");

        foreach (Computer singleComputer in computerEF)
        {
          Console.WriteLine("'" + singleComputer.ComputerId
                       + "'" + singleComputer.Motherboard
                       + "', '" + singleComputer.CPUCores
                       + "', '" + singleComputer.HasWifi
                       + "', '" + singleComputer.HasLTE
                       + "', '" + singleComputer.ReleaseDate
                       + "', '" + singleComputer.Price
                       + "', '" + singleComputer.VideoCard + "'");
        }
      }

    }
  }
}

//What i learned 
// check your databse table if the name are correct both also in the master and the table name in the database.

