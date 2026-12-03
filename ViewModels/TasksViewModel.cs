
using System.Collections.ObjectModel;
using System.Windows.Input;
using TadweenMobile.Constants;
using TadweenMobile.Models;
using TadweenMobile.Services;

namespace TadweenMobile.ViewModels;

public class TasksViewModel
{
    private readonly INavigationService _navigationService;
    private readonly TasksService _tasksService;

    public ObservableCollection<TaskPreview> Tasks
        => _tasksService.Tasks;

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }

    public TasksViewModel(
        INavigationService navigationService,
        TasksService tasksService)
    {
        _navigationService = navigationService;
        _tasksService = tasksService;

        AddTaskCommand = new Command(async () =>
            await _navigationService.NavigateToAsync(AppRoutes.TaskEditor));

        DeleteTaskCommand = new Command<TaskPreview>((task) =>
        {
            if (task is not null)
                _tasksService.DeleteTask(task);
        });
    }
}
