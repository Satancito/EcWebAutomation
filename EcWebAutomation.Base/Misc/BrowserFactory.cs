using EcWebAutomation.Base.Enum;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Misc
{
    public static class BrowserFactory
    {
        public static async Task<IBrowser> CreateBrowserAsync(
            IPlaywright playwright,
            Browser browser,
            bool headless = false)
        {
            return browser switch
            {
                Browser.Edge => await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Channel = "msedge",
                    Args = ["--start-maximized"],
                    Headless = headless
                }),

                Browser.Chrome => await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Channel = "chrome",
                    Args = ["--start-maximized"],
                    Headless = headless
                }),

                Browser.Firefox => await playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = headless
                }),

                _ => throw new ArgumentOutOfRangeException(nameof(browser), browser, "Navegador no soportado")
            };
        }
    }
}
