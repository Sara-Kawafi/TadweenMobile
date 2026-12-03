
namespace TadweenMobile.Models;

public class TaskPreview
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string DueDate { get; set; }
    public bool IsCompleted { get; set; }

    public TaskPreview(
        string title,
        string description,
        string dueDate)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        IsCompleted = false;
    }
}
