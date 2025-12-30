using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Manufacturing.Data.Models
{
    public class DashboardMetrics
    {
       

        public int MachineCount { get; set; }
       
        public int ComponentCount { get; set; }
       
        public int LocationCount { get; set; }
        
        public int ManufacturerCount { get; set; }
    }

}
