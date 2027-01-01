using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JSON.Interface
{
    public interface IComputerSnake
    {
        int ComputerId { get; set; }
        string motherboard { get; set; }
        bool hasWifi { get; set; }
        bool hasLTE { get; set; }
        DateTime? releaseDate { get; set; }
        string videoCard { get; set; }
        int cpuCores { get; set; }
        float price { get; set; }
      
    }
}