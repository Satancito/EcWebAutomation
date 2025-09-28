using EcWebAutomation.Base.Base;
using EcWebAutomation.Base.Config;
using EcWebAutomation.Base.Enum;
using EcWebAutomation.Base.Misc;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Checker
{
    public partial class LegalImpedimentChecker : IChecker<LegalImpedimentCheckerPerson>
    {
        public const string URI = "https://calculadoras.trabajo.gob.ec/impedimento";
        public const string DEFAULT_CONFIG = $"Checkers/{nameof(LegalImpedimentChecker)}";

        public string Description => $"🧱🧱🧱🧱🧱  [VERIFICACIÓN DE IMPEDIMENTO EN EL SECTOR PÚBLICO ] | [{nameof(LegalImpedimentChecker)}]  🧱🧱🧱🧱🧱 ";
        public async Task<LegalImpedimentCheckerConfig> GetConfigAsync(string? configFilename)
        {
            return JsonSerializer.Deserialize<LegalImpedimentCheckerConfig>(await File.ReadAllTextAsync(configFilename!))!;
        }

        public async Task CheckAsync(string? dataFilename, string? configFilename)
        {
            Console.WriteLine(Description);
            configFilename = configFilename ?? DEFAULT_CONFIG;
            LegalImpedimentCheckerConfig config = await GetConfigAsync(configFilename);
            JsonObject data = GetData(dataFilename);
            var people = data["People"]!.AsArray();
            if (people.Count == 0)
                return;
            using var playwright = await Playwright.CreateAsync();
            var browser = await BrowserFactory.CreateBrowserAsync(playwright, config.Browser, config.BrowserHeadLess);
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true,
            });
            var page = await context.NewPageAsync();

            foreach (JsonNode? jsonPerson in people)
            {
                try
                {
                    var person = FromJsonNode(jsonPerson!);
                    Console.Write($"🟩  🔎  VERIFICANDO [{person.Dni}] ➡️ ");
                    await page.GotoAsync(URI, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
                    await page.FillAsync("#txtNumeroDocumento", person.Dni);

                    var buscarBtn = page.GetByRole(AriaRole.Button, new() { Name = "Buscar", Exact = true });
                    if (await buscarBtn.CountAsync() > 0)
                        await buscarBtn.First.ClickAsync();
                    else
                        throw new Exception("Botón buscar no encontrado");

                    await page.WaitForTimeoutAsync(config.WaitTimeoutMilliseconds); //


                    var name = await page
                        .Locator("div:has(label.control-label:has-text('NOMBRES:')) span.form-control")
                        .InnerTextAsync();
                    person.Name = name;


                    var fecha = person.Birthday.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    await page.FillAsync("#txtFechaI", fecha);

                    await page.WaitForTimeoutAsync(config.WaitTimeoutMilliseconds); // 

                    var verificarBtn = page.GetByRole(AriaRole.Button, new() { Name = "VERIFICAR IMPEDIMENTO ", Exact = true });
                    if (await verificarBtn.CountAsync() > 0)
                        await verificarBtn.First.ClickAsync();
                    else
                        throw new Exception("Botón verificar impedimento no encontrado");

                    await page.WaitForTimeoutAsync(config.WaitTimeoutMilliseconds); //

                    var resultDiv = page.Locator("div:has-text('REGISTRA IMPEDIMENTO')").First;

                    await resultDiv.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

                    var content = await resultDiv.InnerTextAsync();

                    bool? hasImpediment = null;
                    if (SiRegex().IsMatch(content))
                        hasImpediment = true;
                    else if (NoRegex().IsMatch(content))
                        hasImpediment = false;
                    if (hasImpediment is not null)
                    {
                        person.HasLegalImpediment = hasImpediment;

                        await page.WaitForTimeoutAsync(1000);

                        await page.ClickAsync(@"#main > app-impedimento > div > div.card-body.my-3 > div.card > div.card-body > div:nth-child(2) > div > button");

                        var download = await page.RunAndWaitForDownloadAsync(async () =>
                        {
                            await page.ClickAsync("body > div.swal2-container.swal2-center.swal2-backdrop-show > div > div.swal2-actions > button.swal2-confirm.swal2-styled"); // <-- tu selector
                        });
                        var pathData = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(dataFilename!);
                        var pathConfig = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(configFilename!);

                        string filesDirectory = $"{pathData.FullPath}/CERTIFICADOS-IMPEDIMENTO-SECTOR-PUBLICO-{nameof(LegalImpedimentChecker)}";
                        Directory.CreateDirectory(filesDirectory);
                        string pdfFilename = $"{filesDirectory}/{(person.HasLegalImpediment.Value ? "SI" : "NO")}_REGISTRA_IMPEDIMENTO___{person.Dni}_{person.Name?.Replace(" ", "_") ?? string.Empty}.pdf";
                        await download.SaveAsAsync(pdfFilename);
                    }
                    
                    UpdateJsonNode(jsonPerson!, person);
                    Console.WriteLine($"[{person.Dni}][{person.Name ?? string.Empty}] REGISTRA IMPEDIMENTO: " + (hasImpediment is null ? "¿No detectado?" : hasImpediment.Value ? "SI" : "NO"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌  [{jsonPerson![nameof(LegalImpedimentCheckerPerson.Dni)]!.GetValue<string>()}] Error en verificación: {ex.Message}");
                }
            }
            SaveData(data, dataFilename);
            await browser.CloseAsync();
        }

        [GeneratedRegex(@"\bSI\b", RegexOptions.IgnoreCase | RegexOptions.Multiline, "es-ES")]
        private static partial Regex SiRegex();
        [GeneratedRegex(@"\bNO\b", RegexOptions.IgnoreCase | RegexOptions.Multiline, "es-ES")]
        private static partial Regex NoRegex();

        public JsonObject GetData(string? dataFilename)
        {
            return IChecker<LegalImpedimentCheckerPerson>.GetDataJsonObject(dataFilename);
        }

        public static LegalImpedimentCheckerPerson FromJsonNode(JsonNode person)
        {
            return LegalImpedimentCheckerPerson.FromJsonNode(person);
        }

        public static void UpdateJsonNode(JsonNode personNode, LegalImpedimentCheckerPerson person)
        {
            LegalImpedimentCheckerPerson.UpdateJsonNode(personNode, person);
        }

        public static void SaveData(JsonObject data, string? dataFilename)
        {
            IChecker<LegalImpedimentCheckerPerson>.SaveDataJsonObject(data, dataFilename);
        }
    }
}
