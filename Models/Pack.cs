using System.Text.Json.Serialization;

namespace Deckbuilder.Models;

public class Pack
{
    [JsonPropertyName("available")]
    public string? Available { get; set; }
    [JsonPropertyName("code")]
    public string? Code { get; set; }
    [JsonPropertyName("id")]
    public int? Id { get; set; }
    [JsonPropertyName("known")]
    public int? Known { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("position")]
    public int? Position { get; set; }
    [JsonPropertyName("total")]
    public int? Total { get; set; }
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
