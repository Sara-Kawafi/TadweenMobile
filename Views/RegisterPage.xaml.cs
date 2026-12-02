
using Microsoft.Extensions.DependencyInjection;
using TadweenMobile.Constants;
using TadweenMobile.Services;

namespace TadweenMobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly INavigationService _navigationService;

    public RegisterPage()
    {
        InitializeComponent();

        _navigationService = Application.Current!
            .Handler!
            .MauiContext!
            .Services!
            .GetRequiredService<INavigationService>();
    }

    private async void Login_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await _navigationService.GoBackAsync();
    }

    private async void CreateAccount_Clicked(
        object sender,
        EventArgs e)
    {
        await _navigationService.NavigateToAsync(AppRoutes.Notes);
    }
}
