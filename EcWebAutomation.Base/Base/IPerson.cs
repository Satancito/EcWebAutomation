using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public interface IPerson<PersonClass> where PersonClass : class
    {
        public static abstract PersonClass FromJsonNode(JsonNode person);
        public static abstract void UpdateJsonNode(JsonNode personNode, PersonClass person);
    }
}
