
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TadweenMobile.Services;

namespace TadweenMobile.ViewModels;

public class TaskEditorViewModel : INotifyPropertyChanged
{
    private readonly TasksService _tasksService;
    private readonly INavigationService _navigationService;

    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime _dueDate = DateTime.Today;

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

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged();
        }
    }

    public DateTime DueDate
    {
        get => _dueDate;
        set
        {
            _dueDate = value;
            OnPropertyChanged();
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public TaskEditorViewModel(
        TasksService tasksService,
        INavigationService navigationService)
    {
        _tasksService = tasksService;
        _navigationService = navigationService;

        SaveCommand = new Command(async () => await SaveAsync());

        CancelCommand = new Command(async () =>
            await _navigationService.GoBackAsync());
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return;

        _tasksService.AddTask(
            Title.Trim(),
            Description.Trim(),
            DueDate);

        await _navigationService.GoBackAsync();
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
