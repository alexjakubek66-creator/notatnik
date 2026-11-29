using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using notatnik.Models;
using notatnik.Services;

namespace notatnik;

public partial class MainWindow : Window
{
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
        StatusTextBlock.Text = $"Plik notatek: {Path.GetFileName(_storageService.FilePath)}";
    }

    private void LoadNotesFromFile()
    {
        var loaded = _storageService.LoadNotes()
            .OrderByDescending(note => note.UpdatedAt);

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
            StatusTextBlock.Text = "Wpisz tytuł lub treść, aby zapisać notatkę.";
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

        _storageService.SaveNotes(_notes);
        UpdateEmptyState();
        StatusTextBlock.Text = $"Zapisano „{title}” do pliku ({DateTime.Now:HH:mm:ss}).";
    }

    private void NewNoteButton_Click(object? sender, RoutedEventArgs e)
    {
        NotesListBox.SelectedItem = null;
        TitleTextBox.Text = string.Empty;
        ContentTextBox.Text = string.Empty;
        DeleteButton.IsEnabled = false;
        StatusTextBlock.Text = "Nowa notatka — wpisz tytuł i treść.";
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
        StatusTextBlock.Text = $"Usunięto notatkę „{deletedTitle}”.";
    }

    private void NotesListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NotesListBox.SelectedItem is Note selectedNote)
        {
            TitleTextBox.Text = selectedNote.Title;
            ContentTextBox.Text = selectedNote.Content;
            DeleteButton.IsEnabled = true;
            StatusTextBlock.Text = $"Wczytano notatkę z {selectedNote.FormattedDate}.";
        }
        else
        {
            DeleteButton.IsEnabled = false;
        }
    }
}
