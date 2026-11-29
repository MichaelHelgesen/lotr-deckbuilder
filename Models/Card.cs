using System.Text.Json.Serialization;

namespace Deckbuilder.Models;

public class Card
{
  [JsonPropertyName("attack")]
  public string? Attack { get; set; }
    [JsonPropertyName("attack_cost")]
  public string? AttackCost { get; set; }
    [JsonPropertyName("attack_star")]
  public string? AttackStar { get; set; }
    [JsonPropertyName("back_flavor")]
  public string? BackFlavor { get; set; }
    [JsonPropertyName("back_text")]
  public string? BackText { get; set; }
    [JsonPropertyName("backimagesrc")]
  public string? Backimagesrc { get; set; }
  [JsonPropertyName("base_threath")]
  public string? BaseThreat { get; set; }
  [JsonPropertyName("base_threat_fixed")]
  public string? BaseThreatFixed { get; set; }
  [JsonPropertyName("base_threat_per_group")]
  public string? BaseThreatPerGroup { get; set; }
  [JsonPropertyName("base_threat_star")]
  public string? BaseThreatStar { get; set; }
  [JsonPropertyName("boost")]
  public string? Boost { get; set; }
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
  public string? Cost { get; set; }
  [JsonPropertyName("cost_per_hero")]
  public string? CostPerHero { get; set; }
  [JsonPropertyName("cost_star")]
  public string? CostStar { get; set; }
  [JsonPropertyName("deck_limit")]
  public string? DeckLimit { get; set; }
  [JsonPropertyName("defense")]
  public string? Defense { get; set; }
  [JsonPropertyName("defense_star")]
  public string? DefenseStar { get; set; }
  [JsonPropertyName("double_sided")]
  public string? DoubleSided { get; set; }
  [JsonPropertyName("duplicated_by")]
  public string? DuplicatedBy { get; set; }
  [JsonPropertyName("errata")]
  public string? Errata { get; set; }
  [JsonPropertyName("escalation_threat")]
  public string? EscalationThreat { get; set; }
  [JsonPropertyName("escalation_threat_fixed")]
  public string? EscalationThreatFixed { get; set; }
  [JsonPropertyName("escalation_threat_star")]
  public string? EscalationThreatStar { get; set; }
  [JsonPropertyName("faction_code")]
  public string? FactionCode { get; set; }
  [JsonPropertyName("faction_name")]
  public string? FactionName { get; set; }
  [JsonPropertyName("flavor")]
  public string? Flavor { get; set; }
  [JsonPropertyName("hand_size")]
  public string? HandSize { get; set; }
  [JsonPropertyName("health")] 
  public string? Health { get; set; }
  [JsonPropertyName("health_per_group")]
  public string? HealthPerGroup { get; set; }
  [JsonPropertyName("health_per_hero")]
  public string? HealthPerHero { get; set; }
  [JsonPropertyName("health_star")]
  public string? HealthStar { get; set; }
  [JsonPropertyName("hidden")]
  public string? Hidden { get; set; }
  [JsonPropertyName("illustrator")]
  public string? Illustrator { get; set; }
  [JsonPropertyName("imagesrc")]
  public string? Imagesrc { get; set; }
  [JsonPropertyName("is_unique")]
  public string? IsUnique { get; set; }
  [JsonPropertyName("linked_card")]
  public string? LinkedCard { get; set; }
  [JsonPropertyName("linked_to_code")]
  public string? LinkedToCode { get; set; }
  [JsonPropertyName("linked_to_name")]
  public string? LinkedToName { get; set; }
  [JsonPropertyName("meta")]
  public string? Meta { get; set; }
  [JsonPropertyName("name")]
  public string? Name { get; set; }
  [JsonPropertyName("octgn_id")]
  public string? OctgnId { get; set; }
  [JsonPropertyName("pack_code")]
  public string? PackCode { get; set; }
  [JsonPropertyName("pack_legacy")]
  public string? PackLegacy { get; set; }
  [JsonPropertyName("pack_name")]
  public string? PackName { get; set; }
  [JsonPropertyName("permanent")]
  public string? Permanent { get; set; }
  [JsonPropertyName("position")]
  public string? Position { get; set; }
  [JsonPropertyName("quantity")]
  public string? Quantity { get; set; }
  [JsonPropertyName("real_name")]
  public string? RealName { get; set; }
  [JsonPropertyName("real_text")]
  public string? RealText { get; set; }
  [JsonPropertyName("real_traits")]
  public string? RealTraits { get; set; }
  [JsonPropertyName("recover_star")]
  public string? RecoverStar { get; set; }
  [JsonPropertyName("resource_energy")]
  public string? ResourceEnergy { get; set; }
  [JsonPropertyName("resource_mental")]
  public string? ResourceMental { get; set; }
  [JsonPropertyName("resource_physical")]
  public string? ResourcePhysical { get; set; }
  [JsonPropertyName("resource_wild")]
  public string? ResourceWild { get; set; }
  [JsonPropertyName("scheme")]
  public string? Scheme { get; set; }
  [JsonPropertyName("scheme_acceleration")]
  public string? SchemeAcceleration { get; set; }
  [JsonPropertyName("scheme_crisis")]
  public string? SchemeCrisis { get; set; }
  [JsonPropertyName("scheme_hazard")]
  public string? SchemeHazard { get; set; }
  [JsonPropertyName("scheme_star")]
  public string? SchemeStar { get; set; }
  [JsonPropertyName("set_position")]
  public string? SetPosition { get; set; }
  [JsonPropertyName("spoiler")]
  public string? Spoiler { get; set; }
  [JsonPropertyName("stage")]
  public string? Stage { get; set; }
  [JsonPropertyName("subname")]
  public string? Subname { get; set; }
  [JsonPropertyName("text")]
  public string? Text { get; set; }
  [JsonPropertyName("threat")]
  public string? Threat { get; set; }
  [JsonPropertyName("threat_fixed")]
  public string? ThreatFixed { get; set; }
  [JsonPropertyName("threat_per_group")]
  public string? ThreatPerGroup { get; set; }
  [JsonPropertyName("threat_Star")]
  public string? ThreatStar { get; set; }
  [JsonPropertyName("thwart")]
  public string? Thwart { get; set; }
  [JsonPropertyName("thwart_cost")]
  public string? ThwartCost { get; set; }
  [JsonPropertyName("thwart_star")]
  public string? ThwartStar { get; set; }
  [JsonPropertyName("traits")]
  public string? Traits { get; set; }
  [JsonPropertyName("type_code")]
  public string? TypeCode { get; set; }
  [JsonPropertyName("type_name")]
  public string? TypeName { get; set; }
    [JsonPropertyName("url")]
  public string? Url { get; set; }

}