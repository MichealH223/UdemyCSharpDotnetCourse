using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JSON.Interface
{
    public interface IComputerSnake
    {
        int computer_id { get; set; }
        string motherboard { get; set; }
        bool has_wifi { get; set; }
        bool has_lte { get; set; }
        DateTime? release_date { get; set; }
        string video_card { get; set; }
        int cpu_cores { get; set; }
        decimal price { get; set; }
      
    }
}