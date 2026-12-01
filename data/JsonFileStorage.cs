using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace lotr_deckbuilder.Data
{
    public class JsonFileStorage
    {
        private readonly string _baseFolder;

        public JsonFileStorage(string baseFolder = "Data")
        {
            _baseFolder = baseFolder;
        }

        public async Task SaveAsync(string fileName, string jsonContent)
        {
            // 1. Sørg for at mappen finnes (oppretter den hvis den ikke eksisterer)
            Directory.CreateDirectory(_baseFolder);

            // 2. Kombiner mappenavn og filnavn på en trygg måte (uavhengig av Windows/Mac/Linux)
            string fullPath = Path.Combine(_baseFolder, fileName);

            using var parsedJson = JsonDocument.Parse(jsonContent);

            var formatedJson = JsonSerializer.Serialize(parsedJson, new JsonSerializerOptions { WriteIndented = true });

            // 3. Skriv JSON-strengen asynkront til filen (overskriver hvis den finnes fra før)
            await File.WriteAllTextAsync(fullPath, formatedJson);
        }
    }
}
