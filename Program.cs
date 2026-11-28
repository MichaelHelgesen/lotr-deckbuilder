using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;

HttpClient client = new HttpClient();

//string responseBody = "";

Console.WriteLine("Enter card");

while (true)
{
    Console.WriteLine("Enter a card number (or 'q' to quit):");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    string response = await fetchCard(input.Trim());
    Console.WriteLine(response);
}
async Task<string> fetchCard(string number)
{
    try
    {
        string card = await client.GetStringAsync($"https://ringsdb.com/api/public/card/{number}");
        Card? cardObj = JsonSerializer.Deserialize<Card>(card);
        foreach (var prop in cardObj.GetType().GetProperties())
        {
            Console.WriteLine($"{prop.Name}: {prop.GetValue(cardObj)}");
        }
        return card;

    }
    catch (HttpRequestException e)
    {
        Console.WriteLine("Message :{0} ", e.Message);
        return e.Message;
    }
}

public record Card(
    [property: JsonPropertyName("type_code")] string TypeCode,
    [property: JsonPropertyName("type_name")] string TypeName,
    [property: JsonPropertyName("sphere_code")] string SphereCode,
    [property: JsonPropertyName("sphere_name")] string SphereName,
    [property: JsonPropertyName("name")] string Name);


