using HeyIHaveThatCard.Api.Data;
using CardModel = HeyIHaveThatCard.Api.Models.Card;

namespace HeyIHaveThatCard.Api.Card;

public static class UpdateCard
{
    public static async Task<IResult> HandleAsync(int id, CardModel input, AppDbContext db)
    {
        var card = await db.Cards.FindAsync(id);
        if (card is null)
            return Results.NotFound();

        if (string.IsNullOrWhiteSpace(input.Name))
            return Results.BadRequest("Name is required.");

        card.Name = input.Name;
        card.ManaCost = input.ManaCost;
        card.Cmc = input.Cmc;
        card.Colors = input.Colors;
        card.ColorIdentity = input.ColorIdentity;
        card.Type = input.Type;
        card.Types = input.Types;
        card.SubTypes = input.SubTypes;
        card.SuperTypes = input.SuperTypes;
        card.Rarity = input.Rarity;
        card.Set = input.Set;
        card.SetName = input.SetName;
        card.Text = input.Text;
        card.Flavor = input.Flavor;
        card.Artist = input.Artist;
        card.Number = input.Number;
        card.Power = input.Power;
        card.Toughness = input.Toughness;
        card.Loyalty = input.Loyalty;
        card.Layout = input.Layout;
        card.MultiverseId = input.MultiverseId;
        card.ImageUrl = input.ImageUrl;
        card.Quantity = input.Quantity < 1 ? 1 : input.Quantity;
        card.Notes = input.Notes;
        card.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Results.Ok(card);
    }
}
