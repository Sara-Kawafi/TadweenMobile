using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using TadweenMobile.Services;

namespace TadweenMobile.ViewModels;

public class LoginViewModel
{
    private readonly INavigationService _navigationService;

    public ICommand LoginCommand { get; }

    public LoginViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        LoginCommand = new Command(async () => await LoginAsync());
    }

    private async Task LoginAsync()
    {
        await _navigationService.NavigateToAsync("//notes");
    }
}

