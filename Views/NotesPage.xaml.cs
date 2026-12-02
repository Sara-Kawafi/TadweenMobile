
using Microsoft.Extensions.DependencyInjection;
using TadweenMobile.ViewModels;

namespace TadweenMobile.Views;

public partial class NotesPage : ContentPage
{
    public NotesPage()
    {
        InitializeComponent();

        BindingContext = Application.Current?
            .Handler?
            .MauiContext?
            .Services?
            .GetRequiredService<NotesViewModel>();
    }
}
