namespace WordGuessGame.Models
{
    public class Game
    {
        public int Id { get; set; }
        public int WordId {  get; set; }
        public Word? Word { get; set; }

        public string CorrectLetters { get; set; } = "";
        public string WrongLetters { get; set; } = "";
        public int WordsGuessedCount { get; set; } = 0; 
        public int TotalScore { get; set; } = 0; 
        public int DifficultyLevel { get; set; } = 1; 
        public string Status { get; set; } = "playing";
        public string VisitedWordIds { get; set; } = "";
        public int LivesLeft { get; set; } = 5;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

