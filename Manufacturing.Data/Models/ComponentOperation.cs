using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manufacturing.Data.Models
{
    public class ComponentOperation
    {
        public long Id { get; set; }
        public long ComponentId { get; set; }
        public Component Component { get; set; }

        public long MachineId { get; set; }
        public Machine Machine { get; set; }

        public string OperationCode { get; set; } = "";
        public string OperationName { get; set; } = "";
        public string OperationDescription { get; set; }
        public OperationType OperationType { get; set; }
    }
}
