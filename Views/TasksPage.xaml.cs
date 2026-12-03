using Microsoft.Extensions.DependencyInjection;
using TadweenMobile.ViewModels;

namespace TadweenMobile.Views;

public partial class TasksPage : ContentPage
{
    public TasksPage()
    {
        InitializeComponent();

        BindingContext = Application.Current?
            .Handler?
            .MauiContext?
            .Services?
            .GetRequiredService<TasksViewModel>();
    }
}