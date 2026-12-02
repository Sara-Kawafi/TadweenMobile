
namespace TadweenMobile.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    private async void EditProfile_Clicked(
        object sender,
        EventArgs e)
    {
        await DisplayAlert(
            "Coming Soon",
            "Profile editing will be available in a later stage.",
            "OK");
    }

    private async void Logout_Clicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("//login");
    }
}
