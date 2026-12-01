using System.Text.Json;
using System.Text.Json.Nodes;
using Deckbuilder.Models;
using System.Linq;

HttpClient client = new HttpClient();




List<Endpoints> endpoints =
[
    new("Coreset", "https://marvelcdb.com/api/public/cards/core"),
    new("Packs", "https://marvelcdb.com/api/public/packs")
];

string mappe = Path.Combine("data", "raw", "marvel");
string filsti = Path.Combine(mappe, "Coreset.json");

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

filsti = Path.Combine(mappe, "Coreset.json");

if (!File.Exists(filsti))
{
    List<Card> tomListe = [];
    return;
}

string json = File.ReadAllText(filsti);
var root = JsonNode.Parse(json)!.AsArray();

var cardList = new List<Card>(); // List to store the linked_card objects

// Get the linked_card property from each card in the JSON array
foreach (var node in root)
{
    if (node?["linked_card"] != null)
        cardList.Add(JsonSerializer.Deserialize<Card>(node?["linked_card"]));
}

Console.WriteLine($"Antall linked cards: {cardList.Count}");


cardList.AddRange(JsonSerializer.Deserialize<List<Card>>(json));

cardList = cardList.OrderBy(card => card.Code).ToList();

foreach (Card card in cardList)
{
    Console.Write(card.Name + ": "); Console.Write(card.Code);
    Console.WriteLine("-");
}

/*
public record Card(
    [property: JsonPropertyName("type_code")] string TypeCode,
    [property: JsonPropertyName("type_name")] string TypeName,
    [property: JsonPropertyName("name")] string Name);
*/

public record Endpoints(string Tittel, string Url);