using HeyIHaveThatCard.Api.Data;
using CardModel = HeyIHaveThatCard.Api.Models.Card;

namespace HeyIHaveThatCard.Api.Card;

public static class GetCardById
{
    public static async Task<IResult> HandleAsync(int id, AppDbContext db)
    {
        return await db.Cards.FindAsync(id) is CardModel card
            ? Results.Ok(card)
            : Results.NotFound();
    }
}
