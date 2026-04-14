namespace HeyIHaveThatCard.Api.Card;

public static class CardEndpoints
{
    public static void MapCardEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/cards");

        group.MapGet("/", GetAllCards.HandleAsync);
        group.MapGet("/{id:int}", GetCardById.HandleAsync);
        group.MapPost("/", CreateCard.HandleAsync);
        group.MapPut("/{id:int}", UpdateCard.HandleAsync);
        group.MapDelete("/{id:int}", DeleteCard.HandleAsync);
    }
}
