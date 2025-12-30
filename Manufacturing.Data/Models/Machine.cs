using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manufacturing.Data.Models
{
    public class Machine
    {

        public long Id { get; set; }
        public string MachineName { get; set; } = "";
        public string MachineSerialNumber { get; set; } = "";
        public long MachineManufacturerId { get; set; }
        public MachineManufacturer MachineManufacturer { get; set; }
        public string MachineModel { get; set; } = "";
        public short YearOfManufacture { get; set; }
        public MachineType TypeOfMachine { get; set; }
        public long LocationId { get; set; }
        public Location Location { get; set; }
    }
}
