using EcWebAutomation.Base.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace EcWebAutomation.Base.Checker
{
    public interface IChecker<PersonClass>: IPerson<PersonClass> where PersonClass: class, IPerson<PersonClass> 
    {
        public const string DEFAULT_DATA_FILENAME = "Data/Data.json";
        public string Description { get; }

        
        public static (string FullPath, string FullFilename) GetFileFullPath(string filename)
        {
            string fullFilename = Path.GetFullPath(filename);
            string fullPath = Path.GetDirectoryName(filename)!;
            return (fullPath, fullFilename);
        }

        public static JsonObject GetDataJsonObject(string? dataFilename)
        {
            var path = GetFileFullPath(dataFilename ?? DEFAULT_DATA_FILENAME);
            Console.WriteLine($"ℹ️  Cargando datos");
            string jsonText = File.ReadAllText(path.FullFilename);
            Console.WriteLine($"Datos cargados correctamente desde \"{path.FullFilename}\".");
            return JsonNode.Parse(jsonText)!.AsObject();
        }

        public static void SaveDataJsonObject(JsonObject data, string? dataFilename)
        {
            var path = GetFileFullPath(dataFilename ?? DEFAULT_DATA_FILENAME);
            Console.WriteLine($"ℹ️  Actualizando data");
            string json = data.ToJsonString(new System.Text.Json.JsonSerializerOptions
            {
                IndentCharacter = ' ',
                IndentSize = 2,
                WriteIndented = true
            });
            File.WriteAllText(path.FullFilename, json);
            Console.WriteLine($"Datos almacenados correctamente en \"{path.FullFilename}\".");
        }

        public Task CheckAsync(string? dataFilename, string? configFilename);
        public JsonObject GetData(string? dataFilename);
        public static abstract void SaveData(JsonObject data, string? dataFilename);


    }
}
