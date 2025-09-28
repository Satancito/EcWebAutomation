using EcWebAutomation.Base.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Config
{
    public class GovermentEmployeeCheckerConfig
    {
        public bool BrowserHeadLess { get; set; } = false;
        public uint WaitTimeoutMilliseconds { get; set; } = 1000;
        public Browser Browser { get; set; } = Browser.Edge;
    }
}
