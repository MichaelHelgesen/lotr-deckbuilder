using System.Text.Json;
using Deckbuilder.Models;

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
List<Card>? items = JsonSerializer.Deserialize<List<Card>>(json);

foreach (Card card in items ?? [])
{
    Console.WriteLine($"{card.LinkedCard}");
}
/*
public record Card(
    [property: JsonPropertyName("type_code")] string TypeCode,
    [property: JsonPropertyName("type_name")] string TypeName,
    [property: JsonPropertyName("name")] string Name);
*/

public record Endpoints(string Tittel, string Url);