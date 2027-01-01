using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JSON.Interface;

namespace JSON.Model
{
    public class ComputerSnake : IComputerSnake
    {
        public int computer_id { get; set; }
        public string motherboard { get; set; } = string.Empty;
        public bool has_wifi { get; set; }
        public bool has_lte { get; set; }
        public DateTime? release_date { get; set; }
        public string video_card { get; set; } = string.Empty;
        public int cpu_cores { get; set; }
        public decimal price { get; set; }
        
    }
}