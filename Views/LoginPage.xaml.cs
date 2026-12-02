
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using TadweenMobile.ViewModels;

namespace TadweenMobile.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is null)
        {
            var services =
                Application.Current?.Handler?.MauiContext?.Services;

            if (services is null)
            {
                Debug.WriteLine("Login: Services are unavailable.");
                return;
            }

            BindingContext =
                services.GetRequiredService<LoginViewModel>();
        }

        Debug.WriteLine(
            $"Login BindingContext: {BindingContext.GetType().Name}");
    }

    private async void Register_Tapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("register");
    }
}
