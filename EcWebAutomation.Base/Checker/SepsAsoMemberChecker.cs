using EcWebAutomation.Base.Base;
using EcWebAutomation.Base.Config;
using EcWebAutomation.Base.Enum;
using EcWebAutomation.Base.Misc;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Checker
{
    public partial class SepsAsoMemberChecker : IChecker<SepsAsoMemberCheckerPerson>
    {
        public const string URI = "https://servicios.seps.gob.ec/gosnf-internet/paginas/consultarSocios.jsf";
        public const string DEFAULT_CONFIG = $"Checkers/{nameof(SepsAsoMemberChecker)}";

        public string Description => $"🧱🧱🧱🧱🧱  [VERIFICACIÓN SI PERTENECE A UNA ASOCIACIÓN DE LA SEPS] | [{nameof(SepsAsoMemberChecker)}]  🧱🧱🧱🧱🧱 ";
        public async Task<SepsAsoMemberCheckerConfig> GetConfigAsync(string? configFilename)
        {
            return JsonSerializer.Deserialize<SepsAsoMemberCheckerConfig>(await File.ReadAllTextAsync(configFilename!))!;
        }

        public async Task CheckAsync(string? dataFilename, string? configFilename)
        {
            Console.WriteLine(Description);
            configFilename = configFilename ?? DEFAULT_CONFIG;
            SepsAsoMemberCheckerConfig config = await GetConfigAsync(configFilename);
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
                    await page.GotoAsync(URI, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });

                    int waitTimeMillis = 1000;
                    var element = page.Locator("[id='frmConsultaSocio:ddlTipoIdentificacion']");
                    await element.ClickAsync();
                    await page.WaitForTimeoutAsync(waitTimeMillis);
                    await page.Keyboard.TypeAsync("CEDULA");
                    await page.Keyboard.PressAsync("Enter");
                    await page.WaitForTimeoutAsync(waitTimeMillis);
                    var dniInput = page.Locator("[id='frmConsultaSocio:txtIdentificacion']");
                    await dniInput.PressSequentiallyAsync(person.Dni);
                    await page.FocusAsync(@"#frmConsultaSocio\:txtrespuestaCaptcha");
                    await page.WaitForTimeoutAsync(waitTimeMillis);



                    var captchaInput = page.Locator("[id='frmConsultaSocio:txtrespuestaCaptcha']");
                    ILocator fechaNacimientoTxt = page.Locator("[id='frmConsultaSocio:calFecNacimiento_input']");
                    ILocator codigoDactilarTxt = page.Locator("[id='frmConsultaSocio:txtCodigoDactilar']");
                    ILocator fechaExpiracionTxt = page.Locator("[id='frmConsultaSocio:calFecCaducidadCedula_input']");
                    bool fechaNacimientoTxtIsVisible = false;
                    while (!fechaNacimientoTxtIsVisible)
                    {
                        await page.WaitForTimeoutAsync(waitTimeMillis);
                        fechaNacimientoTxtIsVisible = await fechaNacimientoTxt.IsVisibleAsync();
                    }
                    var birthday = person.Birthday.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
                    var expiracion = person.DniExpirationDate.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
                    await fechaNacimientoTxt.FillAsync(birthday);
                    await codigoDactilarTxt.PressSequentiallyAsync(person.FingerprintCode, new LocatorPressSequentiallyOptions { Delay = 100 });
                    await fechaExpiracionTxt.FillAsync(expiracion);
                    Console.WriteLine($"[{person.Dni}]");

                    var buscarBtn = page.Locator(@"#frmConsultaSocio\:j_idt72");
                    await buscarBtn.ClickAsync();
                    await page.WaitForTimeoutAsync(4000);
                    var messagesSpan = page.Locator(@"#messages > div > ul > li > span");
                    var textContent = await messagesSpan.TextContentAsync() ?? "";
                    bool no = textContent.Contains("NO pertenece a una organización del Sector No Financiero de la Economía Popular y Solidaría");
                    bool si = textContent.Contains("SI pertenece a una organización del Sector No Financiero de la Economía Popular y Solidaría");
                    bool? isMember = null;
                    if(si)
                    {
                        isMember = true;
                    }
                    else if (no)
                    {
                        isMember = false;
                    }
                    if (isMember is not null)
                    {
                        var pathData = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(dataFilename!);
                        var pathConfig = IChecker<GovermentEmployeeCheckerPerson>.GetFileFullPath(configFilename!);

                        string filesDirectory = $"{pathData.FullPath}/CERTIFICADOS-MIEMBROS-ASO-SEPS-{nameof(LegalImpedimentChecker)}";
                        Directory.CreateDirectory(filesDirectory);
                        string pdfFilename = $"{filesDirectory}/{(isMember!.Value ? "SI" : "NO")}_ES_MIEMBRO_ASO_SEPS___{person.Dni}_{person.Name?.Replace(" ", "_") ?? string.Empty}.pdf";
                        await fechaExpiracionTxt.ClearAsync();
                        await codigoDactilarTxt.ClearAsync();
                        await fechaNacimientoTxt.ClearAsync();
                        await page.EmulateMediaAsync(new() { Media = Media.Screen });
                        await page.PdfAsync(new() { Path = pdfFilename });
                        
                        person.IsSepsAsoMember = isMember;
                    }
                    UpdateJsonNode(jsonPerson!, person);
                    Console.WriteLine($"[{person.Dni}][{person.Name ?? string.Empty}] ES MIEMBRO/PERTENECE A UNA ASO DE LA SEPS: " + (person.IsSepsAsoMember is null ? "¿No detectado?" : (person.IsSepsAsoMember.Value ? "SI" : "NO")));     
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌  [{jsonPerson![nameof(LegalImpedimentCheckerPerson.Dni)]!.GetValue<string>()}] Error en verificación: {ex.Message}\n{ex.StackTrace}");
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
            return IChecker<SepsAsoMemberCheckerPerson>.GetDataJsonObject(dataFilename);
        }

        public static SepsAsoMemberCheckerPerson FromJsonNode(JsonNode person)
        {
            return SepsAsoMemberCheckerPerson.FromJsonNode(person);
        }

        public static void UpdateJsonNode(JsonNode personNode, SepsAsoMemberCheckerPerson person)
        {
            SepsAsoMemberCheckerPerson.UpdateJsonNode(personNode, person);
        }

        public static void SaveData(JsonObject data, string? dataFilename)
        {
            IChecker<SepsAsoMemberCheckerPerson>.SaveDataJsonObject(data, dataFilename);
        }
    }
}
