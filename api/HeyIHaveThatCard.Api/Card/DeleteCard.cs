using HeyIHaveThatCard.Api.Data;

namespace HeyIHaveThatCard.Api.Card;

public static class DeleteCard
{
    public static async Task<IResult> HandleAsync(int id, AppDbContext db)
    {
        var card = await db.Cards.FindAsync(id);
        if (card is null)
            return Results.NotFound();

        db.Cards.Remove(card);
        await db.SaveChangesAsync();

        return Results.NoContent();
    }
}
