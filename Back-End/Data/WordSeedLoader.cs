using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using WordGuessGame.Models;

namespace WordGuessGame.Data;

public static class WordSeedLoader
{
    public static async Task SeedWordsAsync(AppDbContext db, string contentRootPath)
    {
        if (await db.Words.AnyAsync())
        {
            return;
        }

        var seedPath = Path.Combine(contentRootPath, "Data", "word-seed.json");
        if (!File.Exists(seedPath))
        {
            throw new FileNotFoundException("Word seed file was not found.", seedPath);
        }

        var json = await File.ReadAllTextAsync(seedPath);
        var seedEntries = JsonSerializer.Deserialize<List<WordSeedEntry>>(json, JsonOptions);

        if (seedEntries is null || seedEntries.Count == 0)
        {
            throw new InvalidOperationException("Word seed file is empty or invalid.");
        }

        var words = seedEntries
            .Select(entry => new Word
            {
                Text = entry.Text.Trim().ToLowerInvariant(),
                Difficulty = entry.Difficulty
            })
            .ToList();

        db.Words.AddRange(words);
        await db.SaveChangesAsync();
    }

    private static JsonSerializerOptions JsonOptions { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private sealed record WordSeedEntry(string Text, int Difficulty);
}
