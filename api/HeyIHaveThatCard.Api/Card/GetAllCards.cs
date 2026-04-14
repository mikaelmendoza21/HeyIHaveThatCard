using HeyIHaveThatCard.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HeyIHaveThatCard.Api.Card;

public static class GetAllCards
{
    public static async Task<IResult> HandleAsync(AppDbContext db)
    {
        var cards = await db.Cards.ToListAsync();
        return Results.Ok(cards);
    }
}
