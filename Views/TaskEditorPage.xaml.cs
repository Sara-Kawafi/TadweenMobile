
using Microsoft.Extensions.DependencyInjection;
using TadweenMobile.ViewModels;

namespace TadweenMobile.Views;

public partial class TaskEditorPage : ContentPage
{
    public TaskEditorPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is null)
        {
            BindingContext = Application.Current?
            .Handler?
            .MauiContext?
            .Services?
            .GetRequiredService<TaskEditorViewModel>();
        }
    }
}
