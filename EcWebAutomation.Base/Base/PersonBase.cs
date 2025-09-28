using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public class PersonBase
    {
        public string Dni { get; set; } = null!;
        public string FingerprintCode { get; set; } = null!;
        public DateTimeOffset Birthday { get; set; }
        public DateTimeOffset DniExpirationDate { get; set; }
        public string? Name { get; set; } 
    }
}
