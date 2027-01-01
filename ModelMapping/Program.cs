using AutoMapper;
using JSON.Data;
using JSON.Model;


using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace ModelMapping
{
  public class Program
  {
    static void Main(string[] args)
    {

      IConfiguration configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
      //remember you can initialize a computer object and assign it to an interface IComputer 
      IComputer computers = new Computer();
      DataContextDapper dapper = new DataContextDapper(configuration);

  
    
     // var computerJson = File.ReadAllText("Computers.json");
      var computerSnakeJson = File.ReadAllText("ComputersSnake.json");
      Mapper mapper = new Mapper(new MapperConfiguration ((cfg) => {cfg.CreateMap<JSON.Model.ComputerSnake,Computer>()
      .ForMember(destination => destination.ComputerId, options => options.MapFrom(source => source.computer_id))
      .ForMember(destination => destination.Motherboard, options => options.MapFrom(source => source.motherboard))
      .ForMember(destination => destination.HasWifi, options => options.MapFrom(source => source.has_wifi))
      .ForMember(destination => destination.hasLTE, options => options.MapFrom(source => source.has_lte))
      .ForMember(destination => destination.releaseDate, options => options.MapFrom(source => source.release_date))
      .ForMember(destination => destination.videoCard, options => options.MapFrom(source => source.video_card))
      .ForMember(destination => destination.Price, options => options.MapFrom(source => source.price))
      .ForMember(destination => destination.CpuCores, options => options.MapFrom(source => source.cpu_cores))
      ;

      
       }, NullLoggerFactory.Instance));
      //IEnumerable<IComputer>? computersFromJson = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<Computer>>(computerJson);

      IEnumerable<ComputerSnake>? ComputerSnakeObj = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<ComputerSnake>>(computerSnakeJson);
      if (ComputerSnakeObj != null)
      {
        // Map each ComputerSnake to a new Computer object
        //IEnumerable<Computer> computerResult = mapper.Map<IEnumerable<Computer>>(ComputerSnakeObj);
       Console.WriteLine("Automapper Count: " + ComputerSnakeObj.Count());
      }
      //now that we have JsonPropertyAttrubute mapper is not needed for mapping JSON properties to C# properties only if you want to edit the mapping manually
       
       IEnumerable<Computer>? ComputerObjJsonPropertyMapping = System.Text.Json.JsonSerializer.Deserialize<IEnumerable<Computer>>(computerSnakeJson);
       if (ComputerObjJsonPropertyMapping != null)
       {
           Console.WriteLine("Json Property Mapping:" + ComputerObjJsonPropertyMapping.Count());
       }



      // if (computersFromJson != null)
      // {
      //   foreach (var computer in computersFromJson)
      //   {
      //     var sql = "INSERT INTO TutorialsAppScheema.Computer(Motherboard, HasWifi, hasLTE, releaseDate, videoCard ) VALUES ('" + EscapeQuotes(computer.Motherboard) + "', '" + computer.HasWifi + "', '" + computer.hasLTE + "', '" + computer.releaseDate + "', '" +EscapeQuotes(computer.videoCard) + "') ";
      //     dapper.ExecuteQuery(sql);
      //   }
      //     Console.WriteLine("Data Executed Successfully");

      // }
    }
        static string EscapeQuotes(string input)
        {
          return input.Replace("'", "''");
        }
  }
}

