using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JSON.Interface;

namespace JSON.Model
{
    public class ComputerSnake : IComputerSnake
    {
        public int ComputerId { get; set; }
        public string motherboard { get; set; } = string.Empty;
        public bool hasWifi { get; set; }
        public bool hasLTE { get; set; }
        public DateTime? releaseDate { get; set; }
        public string videoCard { get; set; } = string.Empty;
        public int cpuCores { get; set; }
        public float price { get; set; }
        
    }
}