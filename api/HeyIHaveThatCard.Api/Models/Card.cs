namespace HeyIHaveThatCard.Api.Models;

public class Card
{
    public int Id { get; set; }

    // Properties from MtgApiManager.Lib ICard
    public required string Name { get; set; }
    public string? ManaCost { get; set; }
    public float? Cmc { get; set; }
    public string? Colors { get; set; }
    public string? ColorIdentity { get; set; }
    public string? Type { get; set; }
    public string? Types { get; set; }
    public string? SubTypes { get; set; }
    public string? SuperTypes { get; set; }
    public string? Rarity { get; set; }
    public string? Set { get; set; }
    public string? SetName { get; set; }
    public string? Text { get; set; }
    public string? Flavor { get; set; }
    public string? Artist { get; set; }
    public string? Number { get; set; }
    public string? Power { get; set; }
    public string? Toughness { get; set; }
    public string? Loyalty { get; set; }
    public string? Layout { get; set; }
    public string? MultiverseId { get; set; }
    public string? ImageUrl { get; set; }

    // Collection-specific fields
    public int Quantity { get; set; } = 1;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
