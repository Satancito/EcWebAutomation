using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public class SepsAsoMemberCheckerPerson:PersonBase, IPerson<SepsAsoMemberCheckerPerson>
    {
        public bool? IsSepsAsoMember { get; set; }

        public static SepsAsoMemberCheckerPerson FromJsonNode(JsonNode person)
        {
            return new SepsAsoMemberCheckerPerson
            {
                Dni = person[nameof(Dni)]!.GetValue<string>(),
                FingerprintCode = person[nameof(FingerprintCode)]!.GetValue<string>(),
                Birthday = person[nameof(Birthday)]!.GetValue<DateTimeOffset>(),
                DniExpirationDate = person[nameof(DniExpirationDate)]!.GetValue<DateTimeOffset>(),
                Name = person[nameof(Name)]?.GetValue<string?>(),
                IsSepsAsoMember = person[nameof(IsSepsAsoMember)]?.GetValue<bool?>()
            };
        }

        public static void UpdateJsonNode(JsonNode personNode, SepsAsoMemberCheckerPerson person)
        {
            personNode[nameof(Dni)] = person.Dni;
            personNode[nameof(FingerprintCode)] = person.FingerprintCode;
            personNode[nameof(Birthday)] = person.Birthday;
            personNode[nameof(DniExpirationDate)] = person.DniExpirationDate;
            personNode[nameof(Name)] = person.Name;
            personNode[nameof(IsSepsAsoMember)] = person.IsSepsAsoMember;
        }
    }
}
