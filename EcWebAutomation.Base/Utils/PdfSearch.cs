using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace EcWebAutomation.Base.Utils
{
    public static class PdfSearch
    {
        public static IReadOnlyList<int> FindTextPages(string pdfPath, string needle, bool caseInsensitive = true)
        {
            var pages = new List<int>();
            using var doc = PdfDocument.Open(pdfPath);
            var comp = caseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            int i = 1;
            foreach (var page in doc.GetPages())
            {
                var text = page.Text ?? string.Empty;
                // Tip: normaliza espacios, PDFs suelen cortar palabras/lineas
                var norm = Normalize(text);
                if (norm.IndexOf(needle, comp) >= 0)
                    pages.Add(i);
                i++;
            }
            return pages;
        }

        public static bool ContainsText(string pdfPath, string needle, bool caseInsensitive = true) =>
            FindTextPages(pdfPath, needle, caseInsensitive).Count > 0;

        private static string Normalize(string s) =>
            Regex.Replace(s, @"\s+", " ").Trim(); // colapsa espacios/saltos de línea
    }
}
