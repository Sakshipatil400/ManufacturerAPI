using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manufacturing.Data.Models
{
    public class Component
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string ComponentName { get; set; } = "";
        public string PartNo { get; set; } = "";
        public string ECN { get; set; } = "";
    }
}
