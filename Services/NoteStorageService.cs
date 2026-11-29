using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using notatnik.Models;

namespace notatnik.Services;

public partial class NoteStorageService
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private static readonly Encoding Utf8WithoutBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    [GeneratedRegex(@"^## (\d{4}-\d{2}-\d{2} \d{2}:\d{2})\s+[—–-]\s+(.*)$")]
    private static partial Regex EntryHeaderRegex();

    public string FilePath { get; }

    public NoteStorageService(string? filePath = null)
    {
        FilePath = string.IsNullOrWhiteSpace(filePath)
            ? ResolveDefaultFilePath()
            : filePath;
    }

    public List<Note> LoadNotes()
    {
        if (!File.Exists(FilePath))
        {
            return [];
        }

        var rawText = File.ReadAllText(FilePath, Utf8WithoutBom);
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return [];
        }

        var normalized = rawText.Replace("\r\n", "\n").Replace('\r', '\n');
        var lines = normalized.Split('\n');

        var notes = new List<Note>();
        Note? currentNote = null;
        var currentBodyLines = new List<string>();
        var expectHeaderSeparator = false;

        foreach (var line in lines)
        {
            var match = EntryHeaderRegex().Match(line);
            if (match.Success &&
                DateTime.TryParseExact(
                    match.Groups[1].Value,
                    DateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out var parsedDate))
            {
                if (currentNote is not null)
                {
                    FinalizeNote(currentNote, currentBodyLines, removeTrailingSeparator: true);
                    notes.Add(currentNote);
                }

                currentNote = new Note
                {
                    Id = Guid.NewGuid(),
                    Title = match.Groups[2].Value.Trim(),
                    UpdatedAt = parsedDate
                };
                currentBodyLines.Clear();
                expectHeaderSeparator = true;
                continue;
            }

            if (currentNote is null)
            {
                continue;
            }

            if (expectHeaderSeparator)
            {
                expectHeaderSeparator = false;
                if (line.Length == 0)
                {
                    continue;
                }
            }

            currentBodyLines.Add(line);
        }

        if (currentNote is not null)
        {
            FinalizeNote(currentNote, currentBodyLines, removeTrailingSeparator: true);
            notes.Add(currentNote);
        }

        return notes;
    }

    public void SaveNotes(IEnumerable<Note> notes)
    {
        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var blocks = new List<string>();
        foreach (var note in notes)
        {
            var sanitizedTitle = note.Title
                .Replace("\r\n", " ")
                .Replace('\r', ' ')
                .Replace('\n', ' ')
                .Trim();

            var normalizedContent = note.Content
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .TrimEnd('\n');

            var header = $"## {note.UpdatedAt.ToString(DateFormat, CultureInfo.InvariantCulture)} — {sanitizedTitle}";
            var block = string.IsNullOrEmpty(normalizedContent)
                ? header
                : $"{header}\n\n{normalizedContent}";

            blocks.Add(block);
        }

        var output = blocks.Count == 0
            ? string.Empty
            : string.Join("\n\n", blocks) + "\n";

        File.WriteAllText(FilePath, output, Utf8WithoutBom);
    }

    private static void FinalizeNote(Note note, List<string> bodyLines, bool removeTrailingSeparator)
    {
        if (removeTrailingSeparator && bodyLines.Count > 0 && bodyLines[^1].Length == 0)
        {
            bodyLines.RemoveAt(bodyLines.Count - 1);
        }

        note.Content = string.Join(Environment.NewLine, bodyLines);
    }

    private static string ResolveDefaultFilePath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "notatki.md");
            }

            dir = dir.Parent;
        }

        return Path.Combine(Directory.GetCurrentDirectory(), "notatki.md");
    }
}
