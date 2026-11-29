using System;
using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using notatnik.Models;
using notatnik.Services;

namespace notatnik;

public partial class MainWindow : Window
{
    private static readonly IBrush ErrorBrush = SolidColorBrush.Parse("#D13438");

    private readonly NoteStorageService _storageService;
    private readonly ObservableCollection<Note> _notes = [];

    public MainWindow() : this(new NoteStorageService())
    {
    }

    public MainWindow(NoteStorageService storageService)
    {
        InitializeComponent();
        _storageService = storageService;

        LoadNotesFromFile();
        NotesListBox.ItemsSource = _notes;
        UpdateEmptyState();
        SetStatus($"Plik notatek: {Path.GetFileName(_storageService.FilePath)}");
    }

    private void SetStatus(string message, bool isError = false)
    {
        StatusTextBlock.Text = message;
        if (isError)
        {
            StatusTextBlock.Foreground = ErrorBrush;
            StatusTextBlock.Opacity = 1.0;
        }
        else
        {
            StatusTextBlock.ClearValue(TextBlock.ForegroundProperty);
            StatusTextBlock.Opacity = 0.75;
        }
    }

    private void LoadNotesFromFile()
    {
        var loaded = _storageService.LoadNotes();

        _notes.Clear();
        foreach (var note in loaded)
        {
            _notes.Add(note);
        }
    }

    private void UpdateEmptyState()
    {
        EmptyListTextBlock.IsVisible = _notes.Count == 0;
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var title = TitleTextBox.Text?.Trim() ?? string.Empty;
        var content = ContentTextBox.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
        {
            SetStatus("Błąd: wpisz tytuł lub treść, aby zapisać notatkę.", isError: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            title = "Bez tytułu";
            TitleTextBox.Text = title;
        }

        if (NotesListBox.SelectedItem is Note existingNote)
        {
            existingNote.Title = title;
            existingNote.Content = content;
            existingNote.UpdatedAt = DateTime.Now;

            var currentIndex = _notes.IndexOf(existingNote);
            if (currentIndex > 0)
            {
                _notes.Move(currentIndex, 0);
                NotesListBox.SelectedItem = existingNote;
            }
        }
        else
        {
            var newNote = new Note
            {
                Id = Guid.NewGuid(),
                Title = title,
                Content = content,
                UpdatedAt = DateTime.Now
            };

            _notes.Insert(0, newNote);
            NotesListBox.SelectedItem = newNote;
        }

        try
{
    _storageService.SaveNotes(_notes);
    UpdateEmptyState();
    SetStatus($"Zapisano „{title}” ({DateTime.Now:HH:mm:ss}).");
}
catch (Exception ex)
{
    SetStatus($"Nie udało się zapisać: {ex.Message}", isError: true);
}
    }

    private void NewNoteButton_Click(object? sender, RoutedEventArgs e)
    {
        NotesListBox.SelectedItem = null;
        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        DeleteButton.IsEnabled = false;
        SetStatus("Nowa notatka — wpisz tytuł i treść.");
        TitleTextBox.Focus();
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (NotesListBox.SelectedItem is not Note selectedNote)
        {
            return;
        }

        var deletedTitle = selectedNote.Title;
        _notes.Remove(selectedNote);
        _storageService.SaveNotes(_notes);

        NotesListBox.SelectedItem = null;
        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        DeleteButton.IsEnabled = false;
        UpdateEmptyState();
        SetStatus($"Usunięto notatkę „{deletedTitle}”.");
    }

    private void NotesListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesListBox.SelectedItem is Note selectedNote)
        {
            TitleTextBox.Text = selectedNote.Title;
            ContentTextBox.Text = selectedNote.Content;
            DeleteButton.IsEnabled = true;
            SetStatus($"Wczytano notatkę z {selectedNote.FormattedDate}.");
        }
        else
        {
            DeleteButton.IsEnabled = false;
        }
    }
}
