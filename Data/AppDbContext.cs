using Microsoft.EntityFrameworkCore;
using FlashcardsApi.Models;

namespace FlashcardsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Flashcard> Flashcards => Set<Flashcard>();
}