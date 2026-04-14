using Microsoft.EntityFrameworkCore;
using CardModel = HeyIHaveThatCard.Api.Models.Card;

namespace HeyIHaveThatCard.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<CardModel> Cards => Set<CardModel>();
}
