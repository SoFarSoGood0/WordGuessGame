namespace WordGuessGame.Models
{
    public class LeaderboardEntry
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public int TotalScore { get; set; }
        public DateTime DateAchieved { get; set; } = DateTime.UtcNow;
    }
}

