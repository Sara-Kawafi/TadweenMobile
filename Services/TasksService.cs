
using System.Collections.ObjectModel;
using TadweenMobile.Models;

namespace TadweenMobile.Services;

public class TasksService
{
    public ObservableCollection<TaskPreview> Tasks { get; } = new();

    public TasksService()
    {
        Tasks.Add(new TaskPreview(
            "Finish project documentation",
            "Complete the remaining sections of the project.",
            "Today"));

        Tasks.Add(new TaskPreview(
            "Review lecture notes",
            "Go through this week's lecture material.",
            "Tomorrow"));

        Tasks.Add(new TaskPreview(
            "Organize weekly schedule",
            "Plan the tasks and activities for next week.",
            "Nov 29"));

        Tasks.Add(new TaskPreview(
            "Prepare presentation slides",
            "Prepare slides for the upcoming presentation.",
            "Nov 30"));
    }

    public void AddTask(
        string title,
        string description,
        DateTime dueDate)
    {
        var task = new TaskPreview(
            title,
            description,
            dueDate.ToString("MMM dd"));

        Tasks.Insert(0, task);
    }

    public void DeleteTask(TaskPreview task)
    {
        Tasks.Remove(task);
    }
}
