using Microsoft.EntityFrameworkCore;
using WordGuessGame.Models;



namespace WordGuessGame.Data
{
    public class AppDbContext : DbContext
    {
        public  AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        
        {
            
        }

        public DbSet<Word> Words { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<LeaderboardEntry> LeaderboardEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<WordGuessGame.Models.Word>().ToTable("words");

            modelBuilder.Entity<WordGuessGame.Models.Game>().ToTable("games");
            modelBuilder.Entity<WordGuessGame.Models.LeaderboardEntry>().ToTable("leaderboard_entries");

            modelBuilder.Entity<WordGuessGame.Models.Word>().HasIndex(w => w.Text).IsUnique();
        }
    }
}

