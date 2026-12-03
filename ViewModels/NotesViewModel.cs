
using System.Windows.Input;
using TadweenMobile.Constants;
using TadweenMobile.Models;
using TadweenMobile.Services;

namespace TadweenMobile.ViewModels;

public class NotesViewModel
{
    private readonly INavigationService _navigationService;
    private readonly NotesService _notesService;

    public System.Collections.ObjectModel.ObservableCollection<NotePreview> Notes
        => _notesService.Notes;

    public ICommand AddNoteCommand { get; }
    public ICommand EditNoteCommand { get; }
    public ICommand DeleteNoteCommand { get; }

    public NotesViewModel(INavigationService navigationService, NotesService notesService)
    {
        _navigationService = navigationService;
        _notesService = notesService;

        AddNoteCommand = new Command(async () =>
        {
            _notesService.SelectedNote = null;

            await _navigationService.NavigateToAsync(AppRoutes.NoteEditor);
        });

        EditNoteCommand = new Command<NotePreview>(async (note) =>
        {
            if (note is null) return;

            _notesService.SelectedNote = note;

            await _navigationService.NavigateToAsync(AppRoutes.NoteEditor);
        });

        DeleteNoteCommand = new Command<NotePreview>((note) =>
        {
            if (note is not null)
                _notesService.DeleteNote(note);
        });
    }
}
