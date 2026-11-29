using System.Text.Json.Serialization;

namespace Deckbuilder.Models;

public class Pack
{
    [JsonPropertyName("available")]
    public string? Available { get; set; }
    [JsonPropertyName("code")]
    public string? Code { get; set; }
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    [JsonPropertyName("known")]
    public string? Known { get; set; }
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("position")]
    public string? Position { get; set; }
    [JsonPropertyName("total")]
    public string? Total { get; set; }
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
