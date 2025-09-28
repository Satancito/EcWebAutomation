using EcWebAutomation.Base.Base;
using EcWebAutomation.Base.Config;
using EcWebAutomation.Base.Misc;
using EcWebAutomation.Base.Utils;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Checker
{
    public class GovermentEmployeeChecker : IChecker<GovermentEmployeeCheckerPerson>
    {
        public const string URI = "https://calculadoras.trabajo.gob.ec/dependencia";
        public const string DEFAULT_CONFIG = $"Checkers/{nameof(GovermentEmployeeChecker)}";
        public string Description => $"🧱🧱🧱🧱🧱  [VERIFICACIÓN SI ES EMPLEADO DEL SECTOR PÚBLICO] | [{nameof(GovermentEmployeeChecker)}]  🧱🧱🧱🧱🧱";

        public async Task<GovermentEmployeeCheckerConfig> GetConfigAsync(string? configFilename )
        {
            return JsonSerializer.Deserialize<GovermentEmployeeCheckerConfig>(await File.ReadAllTextAsync(configFilename!))!;
        }

        public async Task CheckAsync(string? dataFilename, string? configFilename)
        {
            Console.WriteLine(Description);
            configFilename = configFilename ?? DEFAULT_CONFIG;
            GovermentEmployeeCheckerConfig config = await GetConfigAsync(configFilename);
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

                    var txtDni = page.GetByPlaceholder("Identificación", new PageGetByPlaceholderOptions { Exact = true });
                    await txtDni.FillAsync(person.Dni);

                    var txtBirthday = page.GetByPlaceholder("dd/mm/yyyy", new PageGetByPlaceholderOptions { Exact = true });
                    var birthday = person.Birthday.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    await txtBirthday.FillAsync(birthday);

                    IPage? popup = null;
                    try
                    {
                        popup = await page.RunAndWaitForPopupAsync(async () =>
                        {
                            await page.Keyboard.PressAsync("Tab");
                            await page.Keyboard.PressAsync("Tab");
                            await page.Keyboard.PressAsync("Enter");
                        }, new() { Timeout = 10000 });
                    }
                    catch
                    {
                        Console.WriteLine("⚠ No se abrió ninguna pestaña (popup) en el tiempo esperado.");
                    }
                    if (popup is not null)
                    {
                        await popup.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });

                        var pathData = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(dataFilename!);
                        var pathConfig = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(configFilename!);
                        
                        string filesDirectory = $"{pathData.FullPath}/CERTIFICADOS-EMPLEADO-PUBLICO-{nameof(GovermentEmployeeChecker)}";
                        Directory.CreateDirectory(filesDirectory);
                        var base64 = await popup.EvaluateAsync<string>(
                                @"async () => {
                                    const res = await fetch(location.href);
                                    const blob = await res.blob();

                                    return await new Promise((resolve, reject) => {
                                        const reader = new FileReader();
                                        reader.onloadend = () => resolve((reader.result).split(',')[1]);
                                        reader.onerror = reject;
                                        reader.readAsDataURL(blob);
                                    });
                                }");
                        byte[] bytes = Convert.FromBase64String(base64);
                        string name = $"{Guid.NewGuid().ToString()}.pdf";
                        string pdfFilename = $"{filesDirectory}/{name}";
                        await File.WriteAllBytesAsync(pdfFilename, bytes);
                        bool no = PdfSearch.ContainsText(pdfFilename, "NO existe registro");
                        bool si = PdfSearch.ContainsText(pdfFilename, "SI existe registro");
                        
                        bool? isGovermentEmployee = null;
                        if (si)
                        {
                            isGovermentEmployee = true;
                        }else if(no)
                        {
                            isGovermentEmployee= false;
                        }
                        if(isGovermentEmployee is not null)
                        {
                            string newName = $"{(isGovermentEmployee.Value! ? "SI" : "NO")}_ES_EMPLEADO_PUBLICO___{person.Dni}_{person.Name?.Replace(" ", "_") ?? string.Empty}.pdf";
                            string newPdfFilename = $"{filesDirectory}/{newName}";
                            File.Move(pdfFilename, newPdfFilename);
                            person.IsGovermentEmployee = isGovermentEmployee;
                        }
                            await popup.CloseAsync();
                        await page.WaitForTimeoutAsync(2000);
                    }
                    UpdateJsonNode(jsonPerson!, person);
                    Console.WriteLine($"[{person.Dni}][{person.Name ?? string.Empty}] ES EMPLEADO PÚBLICO: " + (person.IsGovermentEmployee is null ? "¿No detectado?" : (person.IsGovermentEmployee.Value ? "SI" : "NO")));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌  [{jsonPerson![nameof(LegalImpedimentCheckerPerson.Dni)]!.GetValue<string>()}] Error en verificación: {ex.Message}");
                }
            }
            SaveData(data, dataFilename);
            await browser.CloseAsync();
        }

        public JsonObject GetData(string? dataFilename)
        {
            return IChecker<GovermentEmployeeCheckerPerson>.GetDataJsonObject(dataFilename);
        }

        public static GovermentEmployeeCheckerPerson FromJsonNode(JsonNode person)
        {
            return GovermentEmployeeCheckerPerson.FromJsonNode(person);
        }

        public static void UpdateJsonNode(JsonNode personNode, GovermentEmployeeCheckerPerson person)
        {
            GovermentEmployeeCheckerPerson.UpdateJsonNode(personNode, person);
        }

        public static void SaveData(JsonObject data, string? dataFilename)
        {
            IChecker<GovermentEmployeeCheckerPerson>.SaveDataJsonObject(data, dataFilename);
        }
    }
}
