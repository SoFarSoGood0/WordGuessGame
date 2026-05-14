using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WordGuessGame.Data;
using WordGuessGame.Dtos;
using WordGuessGame.Models;
using WordGuessGame.Services;

namespace WordGuessGame.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GameController : ControllerBase
{
    private readonly GameServices _service;
    private readonly AppDbContext _db;

    public GameController(GameServices service, AppDbContext db)
    {
        _service = service;
        _db = db;
    }

    [HttpPost("new")]
    public async Task<IActionResult> NewGame([FromBody] NewGameDto dto)
    {
        var game = await _service.StartNewGameAsync(dto.Difficulty);

        return Ok(new
        {
            game_id = game.Id,
            word_length = game.Word!.Text.Length,
            lives_left = game.LivesLeft,
            status = game.Status,
            words_guessed_count = game.WordsGuessedCount,
            total_score = game.TotalScore
        });
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "ok" });
    }

    [HttpPost("{id}/guess")]
    public async Task<IActionResult> Guess(int id, [FromBody] GuessDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Guess) || dto.Guess.Length != 1)
        {
            return BadRequest("Lütfen tek bir harf girin.");
        }

        var game = await _service.GetGameAsync(id);
        if (game == null)
        {
            return NotFound("Oyun bulunamadı.");
        }

        var letter = dto.Guess[0];
        var correctGuess = game.Word!.Text.Contains(letter.ToString(), StringComparison.OrdinalIgnoreCase);
        game = await _service.GuessLetterAsync(id, letter);

        var wrongLetters = (game.WrongLetters ?? string.Empty)
            .Where(char.IsLetter)
            .ToArray();

        return Ok(new
        {
            game_id = game.Id,
            correct = correctGuess,
            correct_guess = correctGuess,
            correct_letters = game.CorrectLetters.ToCharArray(),
            wrong_letters = wrongLetters,
            lives_left = game.LivesLeft,
            status = game.Status,
            masked_word = GameServices.MaskWord(game.Word!.Text, game.CorrectLetters),
            word = game.Status != "playing" ? game.Word.Text : null,
            words_guessed_count = game.WordsGuessedCount,
            total_score = game.TotalScore,
            word_length = game.Word.Text.Length
        });
    }

    [HttpPost("{id}/guess-word")]
    public async Task<IActionResult> GuessWord(int id, [FromBody] GuessDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Guess))
        {
            return BadRequest(new { message = "Lütfen tahmin ettiğiniz kelimeyi girin." });
        }

        var game = await _service.GetGameAsync(id);
        if (game == null)
        {
            return NotFound("Oyun bulunamadı.");
        }

        if (game.Status != "playing")
        {
            return BadRequest(new { message = "Oyun zaten bitti veya kazanıldı." });
        }

        var currentWord = game.Word!.Text;
        var isCorrect = string.Equals(dto.Guess.Trim(), currentWord, StringComparison.OrdinalIgnoreCase);

        if (isCorrect)
        {
            game = await _service.GuessWordAsync(id, currentWord);
        }
        else
        {
            game = await _service.DecreaseLifeAsync(id);
        }

        if (game == null)
        {
            return NotFound("Oyun bulunamadı veya işlem başarısız.");
        }

        var wrongLetters = (game.WrongLetters ?? string.Empty)
            .Where(char.IsLetter)
            .ToArray();

        return Ok(new
        {
            game_id = game.Id,
            correct = isCorrect,
            wrong_letters = wrongLetters,
            lives_left = game.LivesLeft,
            status = game.Status,
            masked_word = GameServices.MaskWord(game.Word!.Text, game.CorrectLetters),
            word = game.Status != "playing" ? game.Word.Text : null,
            words_guessed_count = game.WordsGuessedCount,
            total_score = game.TotalScore,
            word_length = game.Word.Text.Length
        });
    }

    [HttpGet("{id}/state")]
    public async Task<IActionResult> State(int id)
    {
        var game = await _service.GetGameAsync(id);
        if (game == null)
        {
            return NotFound();
        }

        var wrongLetters = (game.WrongLetters ?? string.Empty)
            .Where(char.IsLetter)
            .ToArray();

        return Ok(new
        {
            correct_letters = game.CorrectLetters.ToCharArray(),
            wrong_letters = wrongLetters,
            lives_left = game.LivesLeft,
            status = game.Status,
            masked_word = GameServices.MaskWord(game.Word!.Text, game.CorrectLetters),
            words_guessed_count = game.WordsGuessedCount,
            total_score = game.TotalScore,
            word_length = game.Word.Text.Length
        });
    }

    [HttpPost("add-word")]
    public async Task<IActionResult> AddWord([FromBody] AddWordDto dto)
    {
        var normalizedText = dto.Text.Trim().ToLowerInvariant();
        var word = new Word
        {
            Text = normalizedText,
            Difficulty = dto.Difficulty
        };

        if (await _db.Words.AnyAsync(w => w.Text == normalizedText))
        {
            return Conflict("Bu kelime zaten veritabanında mevcut.");
        }

        _db.Words.Add(word);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(AddWord), new { id = word.Id }, word);
    }

    [HttpPost("score")]
    public async Task<IActionResult> SaveScore([FromBody] ScoreDto scoreDto)
    {
        if (string.IsNullOrWhiteSpace(scoreDto.Username) || scoreDto.TotalScore <= 0)
        {
            return BadRequest(new { message = "Geçersiz kullanıcı adı veya skor." });
        }

        var entry = new LeaderboardEntry
        {
            Username = scoreDto.Username.Trim(),
            TotalScore = scoreDto.TotalScore,
            DateAchieved = DateTime.UtcNow
        };

        _db.LeaderboardEntries.Add(entry);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Skor başarıyla kaydedildi." });
    }

    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard()
    {
        var leaderboard = await _db.LeaderboardEntries
            .GroupBy(e => e.Username)
            .Select(g => new
            {
                Username = g.Key,
                TotalScore = g.Max(e => e.TotalScore)
            })
            .OrderByDescending(x => x.TotalScore)
            .Take(10)
            .ToListAsync();

        return Ok(leaderboard);
    }
}
