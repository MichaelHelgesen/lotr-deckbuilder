using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;

HttpClient client = new HttpClient();




List<Endpoints> endpoints =
[
    new("Coreset", "https://marvelcdb.com/api/public/cards/core"),
    new("Packs", "https://marvelcdb.com/api/public/packs")
];

/*
foreach (var endpoint in endpoints)
{
    try
    {
        string json = await client.GetStringAsync(endpoint.Url);

        string mappe = Path.Combine("data", "raw", "marvel");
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

public record Card(
    [property: JsonPropertyName("type_code")] string TypeCode,
    [property: JsonPropertyName("type_name")] string TypeName,
    [property: JsonPropertyName("sphere_code")] string SphereCode,
    [property: JsonPropertyName("sphere_name")] string SphereName,
    [property: JsonPropertyName("name")] string Name);


public record Endpoints(string Tittel, string Url);