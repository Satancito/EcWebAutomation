using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Base
{
    public class GovermentEmployeeCheckerPerson:IPerson<GovermentEmployeeCheckerPerson>
    {
        public string Dni { get; set; } = null!;
        public string FingerprintCode { get; set; } = null!;
        public DateTimeOffset Birthday { get; set; }
        public DateTimeOffset DniExpirationDate { get; set; }
        public string? Name { get; set; } 
        public bool? IsGovermentEmployee { get; set; }


        public static GovermentEmployeeCheckerPerson FromJsonNode(JsonNode person)
        {
            return new GovermentEmployeeCheckerPerson
            {
                Dni = person[nameof(Dni)]!.GetValue<string>(),
                FingerprintCode = person[nameof(FingerprintCode)]!.GetValue<string>(),
                Birthday = person[nameof(Birthday)]!.GetValue<DateTimeOffset>(),
                DniExpirationDate = person[nameof(DniExpirationDate)]!.GetValue<DateTimeOffset>(),
                Name = person[nameof(Name)]?.GetValue<string?>(),
                IsGovermentEmployee = person[nameof(IsGovermentEmployee)]?.GetValue<bool?>()
            };
        }

        public static void UpdateJsonNode(JsonNode personNode, GovermentEmployeeCheckerPerson person)
        {
            personNode[nameof(Dni)] = person.Dni;
            personNode[nameof(FingerprintCode)] = person.FingerprintCode;
            personNode[nameof(Birthday)] = person.Birthday;
            personNode[nameof(DniExpirationDate)] = person.DniExpirationDate;
            personNode[nameof(Name)] = person.Name;
            personNode[nameof(IsGovermentEmployee)] = person.IsGovermentEmployee;
        }
    }
}
