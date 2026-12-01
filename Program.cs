using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Deckbuilder.Models;
using lotr_deckbuilder.Clients;
using lotr_deckbuilder.Data;
using lotr_deckbuilder.Services;


/*
List verbene. Skriv ned på papir alt programmet gjør. For eksempel: hente fra API, lagre rå fil, lese rå fil, gjøre om til objekter, flate ut koblede kort, vise i konsollen.

Grupper verbene. Hvilke hører sammen? Hvert knippe blir et substantiv, altså en klasse. Gi dem navn selv.

Flytt koden inn i klassene, ett knippe om gangen, og commit mellom hver flytting.

Legg inn kommandoene fra punkt 1 (sync/list), så slipper du kommentar-av-og-på.
 */

/*
 Verb:
- Hente fra API
- Lagre rå JSON-fil
- Lese rå JSON-fil
- Deserialisere rå JSON til objekt
- Flate ut koblede kort

 */

/*

string mappe = Path.Combine("data", "raw", "marvel");
string filsti = Path.Combine(mappe, "Coreset.json");
string packsFile = Path.Combine(mappe, "Packs.json");
*/
/*
foreach (var endpoint in endpoints)
{
    try
    {
        string json = await client.GetStringAsync(endpoint.Url);

        
        Directory.CreateDirectory(mappe);
        if (!string.IsNullOrEmpty(mappe))
        {
            Directory.CreateDirectory(mappe);
        }

        string filsti = Path.Combine(mappe, $"{endpoint.Tittel}.json");
        using var doc = JsonDocument.Parse(json);
        string formatertJson = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filsti, formatertJson);
    }
    catch (HttpRequestException e)
    {
        Console.WriteLine("Message :{0} ", e.Message);
    }
}
*/
/*
}
*/
/*
string json = File.ReadAllText(filsti);
var root = JsonNode.Parse(json)!.AsArray();

var cardList = new List<Card>(); // List to store the linked_card objects

// Get the linked_card property from each card in the JSON array
foreach (var node in root)
{
    if (node?["linked_card"] != null)
        cardList.Add(JsonSerializer.Deserialize<Card>(node?["linked_card"]));
}


cardList.AddRange(JsonSerializer.Deserialize<List<Card>>(json));

cardList = cardList.OrderBy(card => card.Code).ToList();

foreach (Card card in cardList)
{
    Console.Write(card.Name + ": "); Console.Write(card.Code);
    Console.WriteLine("-");
}


string jsonPAcks = File.ReadAllText(packsFile);

var packList = JsonSerializer.Deserialize<List<Pack>>(jsonPAcks).OrderBy(pack => pack.Id).ToList();

foreach (Pack pack in packList)
{
    Console.Write(pack.Name + ": "); Console.Write(pack.Code);
    Console.WriteLine("-");
}
*/


// 1. Opprett avhengighetene først
using var httpClient = new HttpClient
{
    BaseAddress = new Uri("https://marvelcdb.com/api/public/")
};

var apiClient = new MarvelCdbClient(httpClient);
var storage = new JsonFileStorage("Data");

var dataSyncService = new DataSyncService(apiClient, storage);

await dataSyncService.SyncAsync();