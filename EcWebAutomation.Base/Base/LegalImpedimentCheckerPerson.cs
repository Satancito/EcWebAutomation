using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public class LegalImpedimentCheckerPerson: PersonBase, IPerson<LegalImpedimentCheckerPerson>
    {
        public bool? HasLegalImpediment { get; set; }

        public static LegalImpedimentCheckerPerson FromJsonNode(JsonNode person)
        {
            return new LegalImpedimentCheckerPerson
            {
                Dni = person[nameof(Dni)]!.GetValue<string>(),
                FingerprintCode = person[nameof(FingerprintCode)]!.GetValue<string>(),
                Birthday = person[nameof(Birthday)]!.GetValue<DateTimeOffset>(),
                DniExpirationDate = person[nameof(DniExpirationDate)]!.GetValue<DateTimeOffset>(),
                Name = person[nameof(Name)]?.GetValue<string?>(),
                HasLegalImpediment = person[nameof(HasLegalImpediment)]?.GetValue<bool?>()
            };
        }

        public static void UpdateJsonNode(JsonNode personNode, LegalImpedimentCheckerPerson person)
        {
            personNode[nameof(Dni)] = person.Dni;
            personNode[nameof(FingerprintCode)] = person.FingerprintCode;
            personNode[nameof(Birthday)] = person.Birthday;
            personNode[nameof(DniExpirationDate)] = person.DniExpirationDate;
            personNode[nameof(Name)] = person.Name;
            personNode[nameof(HasLegalImpediment)] = person.HasLegalImpediment;
        }
    }


}
