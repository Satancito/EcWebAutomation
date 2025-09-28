using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Config
{
    public class CheckerInfo
    {
        public string AssemblyFilename { get; set; } = null!;
        public string AssemblyCheckerTypeFullName { get; set; } = null!;
        public string AssemblyPersonTypeFullName { get; set; } = null!;
        public string? CheckerConfigFilename { get; set; }
        public bool Enabled { get; set; }
    }
}
