using System.Text.Json;
using System.Text.Json.Serialization;

HttpClient client = new HttpClient();

string responseBody = "";

// Call asynchronous network methods in a try/catch block to handle exceptions.
try
{
    responseBody = await client.GetStringAsync("https://ringsdb.com/api/public/card/01002");
    Console.WriteLine(responseBody);
}
catch (HttpRequestException e)
{
    Console.WriteLine("\nException Caught!");
    Console.WriteLine("Message :{0} ", e.Message);
}

List<Card> b = [];

Card? card = JsonSerializer.Deserialize<Card>(responseBody);

b.Add(card);

var options = new JsonSerializerOptions { WriteIndented = true };

string json = JsonSerializer.Serialize(b, options);

File.WriteAllText("cards.json", json);


string filsti = "cards.json";

if (!File.Exists(filsti))
{
    List<Card> tomListe = [];
    return;
}

string json2 = File.ReadAllText(filsti);
List<Card>? items = JsonSerializer.Deserialize<List<Card>>(json2);

foreach (Card item in items ?? [])
{
    Console.WriteLine(item.Name);
}

/*
"type_code": "hero",
  "type_name": "Hero",
  "sphere_code": "leadership",
  "sphere_name": "Leadership",
  "position": 2,
  "code": "01002",
  "name": "Théodred",
  "traits": "Noble. Rohan. Warrior.",
  "text": "\u003Cb\u003EResponse:\u003C/b\u003E After Théodred commits to a quest, choose a hero committed to that quest. Add 1 resource to that hero's resource pool.",
  "flavor": "\"Not all is dark. Take courage, Lord of the Mark...\"\n\u003Ccite\u003EGandalf, The Two Towers\u003C/cite\u003E",
  "is_unique": true,
  "threat": 8,
  "willpower": 1,
  "attack": 2,
  "defense": 1,
  "health": 4,
  "deck_limit": 1,
  "has_errata": false,
  "pack_code": "Core",
  "pack_name": "Core Set",
  "illustrator": "Jeff Himmelman",
  "octgnid": "51223bd0-ffd1-11df-a976-0801200c9002",
  "quantity": 1,
  "url": "https://ringsdb.com/card/01002",
  "imagesrc": "/bundles/cards/01002.png",
*/


public record Card(
    [property: JsonPropertyName("type_code")] string TypeCode, 
    [property: JsonPropertyName("type_name")] string TypeName, 
    [property: JsonPropertyName("sphere_code")] string SphereCode,
    [property: JsonPropertyName("sphere_name")] string SphereName,
    [property: JsonPropertyName("name")] string Name);
