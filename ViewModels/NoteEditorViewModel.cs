
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TadweenMobile.Services;

namespace TadweenMobile.ViewModels;

public partial class NoteEditorViewModel
{
    private readonly NotesService _notesService;
    private readonly INavigationService _navigationService;

    private string _title = string.Empty;
    private string _content = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnPropertyChanged();
        }
    }

    public string Content
    {
        get => _content;
        set
        {
            _content = value;
            OnPropertyChanged();
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public NoteEditorViewModel(
    NotesService notesService,
    INavigationService navigationService)
    {
        _notesService = notesService;
        _navigationService = navigationService;

        if (_notesService.SelectedNote is not null)
        {
            Title = _notesService.SelectedNote.Title;
            Content = _notesService.SelectedNote.Content;
        }

        SaveCommand = new Command(async () => await SaveAsync());

        CancelCommand = new Command(async () =>
        {
            _notesService.SelectedNote = null;
            await _navigationService.GoBackAsync();
        });
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return;

        if (_notesService.SelectedNote is not null)
        {
            // Update the existing note
            _notesService.UpdateNote(
                _notesService.SelectedNote,
                Title.Trim(),
                Content.Trim());
        }
        else
        {
            // Create a new note
            _notesService.AddNote(
                Title.Trim(),
                Content.Trim());
        }

        _notesService.SelectedNote = null;

        await _navigationService.GoBackAsync();
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    [RelayCommand]
    private async Task GoBack()
    {
        await Shell.Current.GoToAsync("//notes");
    }
}
