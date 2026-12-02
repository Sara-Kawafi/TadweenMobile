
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

        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () =>
            await _navigationService.GoBackAsync());
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return;

        _notesService.AddNote(Title.Trim(), Content.Trim());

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
