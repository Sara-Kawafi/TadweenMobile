
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TadweenMobile.Models;

public class NotePreview : INotifyPropertyChanged
{
    private string _title;
    private string _preview;
    private string _date;
    private string _content;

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

    public string Preview
    {
        get => _preview;
        set
        {
            _preview = value;
            OnPropertyChanged();
        }
    }

    public string Date
    {
        get => _date;
        set
        {
            _date = value;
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

    public NotePreview(string title, string content, string date)
    {
        _title = title;
        _content = content;
        _date = date;

        _preview = content.Length > 75
            ? content[..75] + "..."
            : content;
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
