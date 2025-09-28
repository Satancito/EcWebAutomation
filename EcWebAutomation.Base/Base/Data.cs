using EcWebAutomation.Base.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public class Data
    {
        public List<PersonBase> People { get; set; } = [];
        public Browser Browser { get; set; }
    }
}
