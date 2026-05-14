namespace WordGuessGame.Models
{
    public class Word
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public int Difficulty { get; set; } = 1;

    }
}

