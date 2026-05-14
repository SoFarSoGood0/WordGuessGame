using Microsoft.EntityFrameworkCore;
using WordGuessGame.Data;
using WordGuessGame.Models;

namespace WordGuessGame.Services;

public class GameServices
{
    private readonly AppDbContext _db;

    public GameServices(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Game> StartNewGameAsync(int difficulty = 1, int lives = 5)
    {
        var initialLives = difficulty switch
        {
            1 => 3,
            2 => 5,
            3 => 7,
            _ => 5,
        };

        lives = initialLives;

        var word = await GetRandomWordAsync(difficulty);
        if (word == null)
        {
            throw new InvalidOperationException("Uygun kelime bulunamadı.");
        }

        var game = new Game
        {
            WordId = word.Id,
            CorrectLetters = string.Empty,
            WrongLetters = string.Empty,
            LivesLeft = lives,
            Status = "playing",
            DifficultyLevel = difficulty,
            WordsGuessedCount = 0,
            TotalScore = 0,
            VisitedWordIds = FormatVisitedWordIds(new[] { word.Id })
        };

        _db.Games.Add(game);
        await _db.SaveChangesAsync();
        await _db.Entry(game).Reference(g => g.Word).LoadAsync();
        return game;
    }

    private static int CalculateRoundScore(Game game)
    {
        return game.Word?.Text.Length * game.DifficultyLevel * 10 ?? 0;
    }

    private static HashSet<int> ParseVisitedWordIds(string? visitedWordIds)
    {
        var ids = new HashSet<int>();

        if (string.IsNullOrWhiteSpace(visitedWordIds))
        {
            return ids;
        }

        foreach (var part in visitedWordIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (int.TryParse(part, out var id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    private static string FormatVisitedWordIds(IEnumerable<int> ids)
    {
        return "," + string.Join(',', ids.Distinct()) + ",";
    }

    private async Task<Game> ContinueGameWithNewWordAsync(Game game)
    {
        game.WordsGuessedCount++;
        game.TotalScore += CalculateRoundScore(game);

        var visitedIds = ParseVisitedWordIds(game.VisitedWordIds);
        visitedIds.Add(game.WordId);

        var nextWord = await GetRandomWordAsync(game.DifficultyLevel, visitedIds);
        if (nextWord == null)
        {
            game.Status = "won";
            game.CorrectLetters = game.Word!.Text.ToLowerInvariant();
            game.VisitedWordIds = FormatVisitedWordIds(visitedIds);
        }
        else
        {
            game.WordId = nextWord.Id;
            game.Word = nextWord;
            game.CorrectLetters = string.Empty;
            game.WrongLetters = string.Empty;
            visitedIds.Add(nextWord.Id);
            game.VisitedWordIds = FormatVisitedWordIds(visitedIds);
        }

        _db.Games.Update(game);
        await _db.SaveChangesAsync();

        if (game.Word != null)
        {
            await _db.Entry(game).Reference(g => g.Word).LoadAsync();
        }

        return game;
    }

    public async Task<Game> GuessLetterAsync(int gameId, char letter)
    {
        var game = await GetGameAsync(gameId);
        if (game == null)
        {
            throw new InvalidOperationException("Oyun bulunamadı.");
        }

        if (game.Status != "playing")
        {
            return game;
        }

        var guessedLetter = char.ToLowerInvariant(letter).ToString();
        if (game.CorrectLetters.Contains(guessedLetter) || game.WrongLetters.Contains(guessedLetter))
        {
            return game;
        }

        var wordTextLower = game.Word!.Text.ToLowerInvariant();
        if (wordTextLower.Contains(guessedLetter))
        {
            game.CorrectLetters += guessedLetter;

            var requiredLetters = wordTextLower
                .Distinct()
                .Where(char.IsLetter)
                .ToArray();

            var foundLetters = requiredLetters.All(c => game.CorrectLetters.Contains(c));
            if (foundLetters)
            {
                return await ContinueGameWithNewWordAsync(game);
            }
        }
        else
        {
            game.WrongLetters += guessedLetter;
            game.LivesLeft--;

            if (game.LivesLeft <= 0)
            {
                game.Status = "lost";
            }
        }

        _db.Games.Update(game);
        await _db.SaveChangesAsync();
        return game;
    }

    public static string MaskWord(string word, string correctLetters)
    {
        var lower = word.ToLowerInvariant();
        var sb = new System.Text.StringBuilder();

        foreach (var c in lower)
        {
            if (!char.IsLetter(c))
            {
                sb.Append(c);
                continue;
            }

            sb.Append(correctLetters.Contains(c) ? c : '_');
        }

        return sb.ToString();
    }

    public async Task<Game?> DecreaseLifeAsync(int gameId)
    {
        var game = await GetGameAsync(gameId);
        if (game == null || game.Status != "playing")
        {
            return game;
        }

        game.LivesLeft--;
        if (game.LivesLeft <= 0)
        {
            game.Status = "lost";
        }

        _db.Games.Update(game);
        await _db.SaveChangesAsync();
        return game;
    }

    private async Task<Word?> GetRandomWordAsync(int difficultyLevel, HashSet<int>? excludedIds = null)
    {
        excludedIds ??= new HashSet<int>();

        var eligibleWords = await _db.Words
            .Where(w => w.Difficulty == difficultyLevel)
            .ToListAsync();

        if (excludedIds.Count > 0)
        {
            eligibleWords = eligibleWords
                .Where(w => !excludedIds.Contains(w.Id))
                .ToList();
        }

        if (eligibleWords.Count == 0)
        {
            return null;
        }

        return eligibleWords[Random.Shared.Next(eligibleWords.Count)];
    }

    public async Task<Game?> GuessWordAsync(int gameId, string correctWord)
    {
        var game = await GetGameAsync(gameId);
        if (game == null || game.Status != "playing")
        {
            return game;
        }

        if (game.Word == null)
        {
            return game;
        }

        if (!string.Equals(correctWord.Trim(), game.Word.Text, StringComparison.OrdinalIgnoreCase))
        {
            return await DecreaseLifeAsync(gameId);
        }

        game.CorrectLetters = game.Word.Text.ToLowerInvariant();
        return await ContinueGameWithNewWordAsync(game);
    }

    public async Task<Game?> GetGameAsync(int id)
    {
        return await _db.Games
            .Include(g => g.Word)
            .FirstOrDefaultAsync(g => g.Id == id);
    }
}
