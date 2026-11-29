using System.Text.Json.Serialization;

namespace Deckbuilder.Models;

public class Card
{
public string? Attack { get; set;}
public string? AttackCost { get; set;}
public string? AttackStar { get; set;}
public string? BackFlavor { get; set;}
public string? BackText { get; set;}
public string? Backimagesrc { get; set;}
public string? BaseThreat { get; set;}
public string? BaseThreatFixed { get; set;}
public string? BaseThreatPerGroup { get; set;}
public string? BaseThreatStar { get; set;}
public string? Boost { get; set;}
public string? BoostStar { get; set;}
public string? CardSetCode { get; set;}
public string? CardSetName { get; set;}
public string? CardSetTypeNameCode { get; set;}
public string? Code { get; set;}
public string? Cost { get; set;}
public string? CostPerHero { get; set;}
public string? CostStar { get; set;}
public string? DeckLimit { get; set;}
public string? Defense { get; set;}
public string? DefenseStar { get; set;}
public string? DoubleSided { get; set;}
public string? DuplicatedBy { get; set;}
public string? Errata { get; set;}
public string? EscalationThreat { get; set;}
public string? EscalationThreatFixed { get; set;}
public string? EscalationThreatStar { get; set;}
public string? FactionCode { get; set;}
public string? FactionName { get; set;}
public string? Flavor { get; set;}
public string? HandSize { get; set;}
public string? Health { get; set;}
public string? HealthPerGroup { get; set;}
public string? HealthPerHero { get; set;}
public string? HealthStar { get; set;}
public string? Hidden { get; set;}
public string? Illustrator { get; set;}
public string? Imagesrc { get; set;}
public string? IsUnique { get; set;}
public string? LinkedCard { get; set;}
public string? LinkedToCode { get; set;}
public string? LinkedToName { get; set;}
public string? Meta { get; set;}
[JsonPropertyName("name")]
public string? Name { get; set;}
public string? OctgnId { get; set;}
public string? PackCode { get; set;}
public string? PackLegacy { get; set;}
public string? PackName { get; set;}
public string? Permanent { get; set;}
public string? Position { get; set;}
public string? Quantity { get; set;}
public string? RealName { get; set;}
public string? RealText { get; set;}
public string? RealTraits { get; set;}
public string? RecoverStar { get; set;}
public string? ResourceEnergy { get; set;}
public string? ResourceMental { get; set;}
public string? ResourcePhysical { get; set;}
public string? ResourceWild { get; set;}
public string? Scheme { get; set;}
public string? SchemeAcceleration { get; set;}
public string? SchemeCrisis { get; set;}
public string? SchemeHazard { get; set;}
public string? SchemeStar { get; set;}
public string? SetPosition { get; set;}
public string? Spoiler { get; set;}
public string? Stage { get; set;}
public string? Subname { get; set;}
public string? Text { get; set;}
public string? Threat { get; set;}
public string? ThreatFixed { get; set;}
public string? ThreatPerGroup { get; set;}
public string? ThreatStar { get; set;}
public string? Thwart { get; set;}
public string? ThwartCost { get; set;}
public string? ThwartStar { get; set;}
public string? Traits { get; set;}
[JsonPropertyName("type_code")]
public string? TypeCode { get; set;}
[JsonPropertyName("type_name")]
public string? TypeName { get; set;}
public string? Url { get; set;}

}