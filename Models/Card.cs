using System.Text.Json.Serialization;

namespace Deckbuilder.Models;

public class Card
{
  [JsonPropertyName("attack")]
  public int? Attack { get; set; }
  [JsonPropertyName("attack_cost")]
  public int? AttackCost { get; set; }
  [JsonPropertyName("attack_star")]
  public bool? AttackStar { get; set; }
  [JsonPropertyName("back_flavor")]
  public string? BackFlavor { get; set; }
  [JsonPropertyName("back_text")]
  public string? BackText { get; set; }
  [JsonPropertyName("backimagesrc")]
  public string? Backimagesrc { get; set; }
  [JsonPropertyName("base_threath")]
  public string? BaseThreat { get; set; }
  [JsonPropertyName("base_threat_fixed")]
  public bool? BaseThreatFixed { get; set; }
  [JsonPropertyName("base_threat_per_group")]
  public bool? BaseThreatPerGroup { get; set; }
  [JsonPropertyName("base_threat_star")]
  public bool? BaseThreatStar { get; set; }
  [JsonPropertyName("boost")]
  public int? Boost { get; set; }
  public string? BoostStar { get; set; }
  [JsonPropertyName("card_set_code")]
  public string? CardSetCode { get; set; }
  [JsonPropertyName("card_set_name")]
  public string? CardSetName { get; set; }
  [JsonPropertyName("card_set_type_name_code")]
  public string? CardSetTypeNameCode { get; set; }
  [JsonPropertyName("code")]
  public string? Code { get; set; }
  [JsonPropertyName("cost")]
  public int? Cost { get; set; }
  [JsonPropertyName("cost_per_hero")]
  public bool? CostPerHero { get; set; }
  [JsonPropertyName("cost_star")]
  public bool? CostStar { get; set; }
  [JsonPropertyName("deck_limit")]
  public int? DeckLimit { get; set; }
  [JsonPropertyName("defense")]
  public int? Defense { get; set; }
  [JsonPropertyName("defense_star")]
  public bool? DefenseStar { get; set; }
  [JsonPropertyName("double_sided")]
  public bool? DoubleSided { get; set; }
  [JsonPropertyName("duplicated_by")]
  public List<string>? DuplicatedBy { get; set; }
  [JsonPropertyName("errata")]
  public string? Errata { get; set; }
  [JsonPropertyName("escalation_threat")]
  public int? EscalationThreat { get; set; }
  [JsonPropertyName("escalation_threat_fixed")]
  public bool? EscalationThreatFixed { get; set; }
  [JsonPropertyName("escalation_threat_star")]
  public bool? EscalationThreatStar { get; set; }
  [JsonPropertyName("faction_code")]
  public string? FactionCode { get; set; }
  [JsonPropertyName("faction_name")]
  public string? FactionName { get; set; }
  [JsonPropertyName("flavor")]
  public string? Flavor { get; set; }
  [JsonPropertyName("hand_size")]
  public int? HandSize { get; set; }
  [JsonPropertyName("health")]
  public int? Health { get; set; }
  [JsonPropertyName("health_per_group")]
  public bool? HealthPerGroup { get; set; }
  [JsonPropertyName("health_per_hero")]
  public bool? HealthPerHero { get; set; }
  [JsonPropertyName("health_star")]
  public bool? HealthStar { get; set; }
  [JsonPropertyName("hidden")]
  public bool? Hidden { get; set; }
  [JsonPropertyName("illustrator")]
  public string? Illustrator { get; set; }
  [JsonPropertyName("imagesrc")]
  public string? Imagesrc { get; set; }
  [JsonPropertyName("is_unique")]
  public bool? IsUnique { get; set; }
  //[JsonPropertyName("linked_card")]
  //public string? LinkedCard { get; set; }
  [JsonPropertyName("linked_to_code")]
  public string? LinkedToCode { get; set; }
  [JsonPropertyName("linked_to_name")]
  public string? LinkedToName { get; set; }
  [JsonPropertyName("meta")]
  public CardMeta? Meta { get; set; }
  [JsonPropertyName("name")]
  public string? Name { get; set; }
  [JsonPropertyName("octgn_id")]
  public string? OctgnId { get; set; }
  [JsonPropertyName("pack_code")]
  public string? PackCode { get; set; }
  [JsonPropertyName("pack_legacy")]
  public bool? PackLegacy { get; set; }
  [JsonPropertyName("pack_name")]
  public string? PackName { get; set; }
  [JsonPropertyName("permanent")]
  public bool? Permanent { get; set; }
  [JsonPropertyName("position")]
  public int? Position { get; set; }
  [JsonPropertyName("quantity")]
  public int? Quantity { get; set; }
  [JsonPropertyName("real_name")]
  public string? RealName { get; set; }
  [JsonPropertyName("real_text")]
  public string? RealText { get; set; }
  [JsonPropertyName("real_traits")]
  public string? RealTraits { get; set; }
  [JsonPropertyName("recover_star")]
  public bool? RecoverStar { get; set; }
  [JsonPropertyName("resource_energy")]
  public int? ResourceEnergy { get; set; }
  [JsonPropertyName("resource_mental")]
  public int? ResourceMental { get; set; }
  [JsonPropertyName("resource_physical")]
  public int? ResourcePhysical { get; set; }
  [JsonPropertyName("resource_wild")]
  public int? ResourceWild { get; set; }
  [JsonPropertyName("scheme")]
  public int? Scheme { get; set; }
  [JsonPropertyName("scheme_acceleration")]
  public int? SchemeAcceleration { get; set; }
  [JsonPropertyName("scheme_crisis")]
  public int? SchemeCrisis { get; set; }
  [JsonPropertyName("scheme_hazard")]
  public int? SchemeHazard { get; set; }
  [JsonPropertyName("scheme_star")]
  public bool? SchemeStar { get; set; }
  [JsonPropertyName("set_position")]
  public int? SetPosition { get; set; }
  [JsonPropertyName("spoiler")]
  public int? Spoiler { get; set; }
  [JsonPropertyName("stage")]
  public string? Stage { get; set; }
  [JsonPropertyName("subname")]
  public string? Subname { get; set; }
  [JsonPropertyName("text")]
  public string? Text { get; set; }
  [JsonPropertyName("threat")]
  public int? Threat { get; set; }
  [JsonPropertyName("threat_fixed")]
  public bool? ThreatFixed { get; set; }
  [JsonPropertyName("threat_per_group")]
  public bool? ThreatPerGroup { get; set; }
  [JsonPropertyName("threat_Star")]
  public bool? ThreatStar { get; set; }
  [JsonPropertyName("thwart")]
  public int? Thwart { get; set; }
  [JsonPropertyName("thwart_cost")]
  public int? ThwartCost { get; set; }
  [JsonPropertyName("thwart_star")]
  public bool? ThwartStar { get; set; }
  [JsonPropertyName("traits")]
  public string? Traits { get; set; }
  [JsonPropertyName("type_code")]
  public string? TypeCode { get; set; }
  [JsonPropertyName("type_name")]
  public string? TypeName { get; set; }
  [JsonPropertyName("url")]
  public string? Url { get; set; }
    public sealed record CardMeta
    {
        [JsonPropertyName("colors")] 
        public List<string>? Colors { get; init; }
        [JsonPropertyName("offset")] 
        public string? Offset { get; init; }
    }
    public sealed record CardDuplicatedBy
    {
        [JsonPropertyName("duplicated_by")]
        public List<string>? test { get; init; }
    }
}