
using Microsoft.Extensions.DependencyInjection;
using TadweenMobile.ViewModels;

namespace TadweenMobile.Views;

public partial class NoteEditorPage : ContentPage
{
    public NoteEditorPage()
    {
        InitializeComponent();

        BindingContext = Application.Current?
            .Handler?
            .MauiContext?
            .Services?
            .GetRequiredService<NoteEditorViewModel>();
    }
}
