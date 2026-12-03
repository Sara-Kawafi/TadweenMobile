using System.Collections.ObjectModel;
using TadweenMobile.Models;

namespace TadweenMobile.Services
{
    public class NotesService
    {
        public ObservableCollection<NotePreview> Notes { get; } = new();
        public NotePreview? SelectedNote { get; set; }

        public NotesService()
        {
            Notes.Add(new NotePreview(
                "Project Ideas",
                "Ideas and features to consider for my next project...",
                "Today"));

            Notes.Add(new NotePreview(
                "Shopping List",
                "Milk, bread, eggs and a few other things...",
                "Yesterday"));

            Notes.Add(new NotePreview(
                "Lecture Notes",
                "Important points from this week's lecture...",
                "Nov 24"));
        }

        public void AddNote(string title, string content)
        {
            var note = new NotePreview(
                title,
                content,
                DateTime.Now.ToString("MMM dd"));

            Notes.Insert(0, note);
        }

        public void UpdateNote(NotePreview note, string title, string content)
        {
            note.Title = title;
            note.Content = content;

            note.Preview = content.Length > 75
                ? content[..75] + "..."
                : content;

            note.Date = DateTime.Now.ToString("MMM dd");
        }
        public void DeleteNote(NotePreview note)
        {
            Notes.Remove(note);
        }
    }
}
