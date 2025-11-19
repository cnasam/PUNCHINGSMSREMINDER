using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Punching.DataClass
{
    public partial class PunchingAlert
    {
        public string? Empcode { get; set; }
        public DateTime? TraDt { get; set; }
        public int? Count { get; set; }
    }
}
