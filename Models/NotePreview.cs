using System;
using System.Collections.Generic;
using System.Text;

namespace TadweenMobile.Models
{
    public class NotePreview
    {
        public string Title { get; set; }
        public string Preview { get; set; }
        public string Date { get; set; }
        public string Content { get; set; }

        public NotePreview(string title, string content, string date)
        {
            Title = title;
            Content = content;
            Date = date;

            Preview = content.Length > 75
                ? content[..75] + "..."
                : content;
        }
    }
}
