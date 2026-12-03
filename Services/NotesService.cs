using System.Collections.ObjectModel;
using TadweenMobile.Models;

namespace TadweenMobile.Services
{
    public class NotesService
    {
        public ObservableCollection<NotePreview> Notes { get; } = new();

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

        public void DeleteNote(NotePreview note)
        {
            Notes.Remove(note);
        }
    }
}
