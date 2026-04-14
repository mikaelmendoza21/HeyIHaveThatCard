using HeyIHaveThatCard.Api.Data;
using CardModel = HeyIHaveThatCard.Api.Models.Card;

namespace HeyIHaveThatCard.Api.Card;

public static class CreateCard
{
    public static async Task<IResult> HandleAsync(CardModel card, AppDbContext db)
    {
        if (string.IsNullOrWhiteSpace(card.Name))
            return Results.BadRequest("Name is required.");

        if (card.Quantity < 1)
            card.Quantity = 1;

        card.CreatedAt = DateTime.UtcNow;
        card.UpdatedAt = DateTime.UtcNow;

        db.Cards.Add(card);
        await db.SaveChangesAsync();

        return Results.Created($"/api/cards/{card.Id}", card);
    }
}
