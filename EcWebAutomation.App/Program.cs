
using EcWebAutomation.Base.Base;
using EcWebAutomation.Base.Checker;
using EcWebAutomation.Base.Config;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Reflection;
using System.Text;
using System.Text.Json;
using static System.Console;
using static System.Runtime.InteropServices.JavaScript.JSType;

const string DATA_FILENAME = "Data/Data.json";
const string CONFIG_FILENAME = "Config/Config.json";

Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
Console.InputEncoding = new UTF8Encoding(false);

Option<FileInfo> optionDataFilename = new Option<FileInfo>("--Data", ["--DataFile", "--DataFilename","--Filename", "--File", "-d", "-D", "--data"])
{
    Description = "Path/Ruta del archivo de datos.",
    DefaultValueFactory = (fileInfo) => { return new FileInfo(DATA_FILENAME);  }
};

Option<FileInfo> optionConfigFilename = new Option<FileInfo>("--Config", ["--ConfigFile", "--CheckerConfigFilename", "--Cfg", "-c", "-C", "--checkerConfig"])
{
    Description = "Path/Ruta del archivo de datos.",
    DefaultValueFactory = (fileInfo) => { return new FileInfo(CONFIG_FILENAME); }
};

var rootCommand = new RootCommand("EcuadorWebAutomationApp");
rootCommand.Options.Add(optionDataFilename);
rootCommand.Options.Add(optionConfigFilename);

Command checkCommand = new("Check", "Aplica los diferentes checks a los registros del archivo de datos.");
//Command showCommand = new("Show", "Muestra los registros del archivo de datos.");

checkCommand.SetAction(async (result) =>
{
    FileInfo dataFile = result.GetValue(optionDataFilename)!;
    FileInfo configFile = result.GetValue(optionConfigFilename)!;
    await ApplyCheckers(dataFile, configFile);
});

rootCommand.Subcommands.Add(checkCommand);
//rootCommand.Subcommands.Add(showCommand);

int exitCode = await rootCommand.Parse(args).InvokeAsync();
Console.Write("Presiona Enter para finalizar 🔽 ");
Console.ReadLine();
return exitCode;

async Task<Config> GetConfigAsync(string filename)
{
    WriteLine($"ℹ️  Cargando configuración desde \"{filename}\"");
    string jsonContent = await File.ReadAllTextAsync(filename);
    var result = JsonSerializer.Deserialize<Config>(jsonContent)!;
    WriteLine("Configuración cargada correctamente...");
    return result;
}

async Task ApplyCheckers(
            FileInfo dataFile,
            FileInfo configFile,
            CancellationToken cancellationToken = default)
{
    Console.WriteLine($"ℹ️  Aplicando checkers a los datos");
    ArgumentNullException.ThrowIfNull(dataFile);
    ArgumentNullException.ThrowIfNull(configFile);
    var appConfig = await GetConfigAsync(configFile.FullName);
    foreach (CheckerInfo checkerConfig in appConfig.Checkers)
    {
        if (!checkerConfig.Enabled) continue;
        if (!File.Exists(checkerConfig.AssemblyFilename))
            throw new FileNotFoundException($"No se encontró el DLL en '{checkerConfig.AssemblyFilename}'.");
        if (checkerConfig.CheckerConfigFilename is not null & !File.Exists(checkerConfig.CheckerConfigFilename))
            throw new FileNotFoundException($"No se encontró el archivo de configuración en '{checkerConfig.CheckerConfigFilename}'.");
        Assembly assembly = Assembly.LoadFrom(checkerConfig.AssemblyFilename);
        var checkerType = assembly.GetType(checkerConfig.AssemblyCheckerTypeFullName, throwOnError: false, ignoreCase: false);
        var personType = assembly.GetType(checkerConfig.AssemblyPersonTypeFullName, throwOnError: false, ignoreCase: false);

        if (checkerType is null)
            throw new TypeLoadException($"No se encontró el tipo '{checkerConfig.AssemblyCheckerTypeFullName}' dentro de '{checkerConfig.AssemblyFilename}'.");

        if (personType is null)
            throw new TypeLoadException($"No se encontró el tipo '{checkerConfig.AssemblyPersonTypeFullName}' dentro de '{checkerConfig.AssemblyFilename}'.");


        Console.WriteLine($"✅  CHECKER [{checkerType.Name}]");

        var instance = Activator.CreateInstance(checkerType)
        ?? throw new InvalidOperationException($"No se pudo instanciar {checkerType.FullName}.");

        var mi = checkerType.GetMethod(
            name: "CheckAsync",
            types: new[] { typeof(string), typeof(string) }
        ) ?? throw new MissingMethodException(checkerType.FullName, "CheckAsync(string, string)");

        var taskObj = mi.Invoke(instance, [dataFile.FullName, checkerConfig.CheckerConfigFilename])
            ?? throw new InvalidOperationException("El método devolvió null (se esperaba Task).");

        if (taskObj is not Task t)
            throw new InvalidOperationException($"El método {mi.Name} no devuelve Task.");

        await t;
    }
}



