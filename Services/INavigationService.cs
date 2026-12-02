using System;
using System.Collections.Generic;
using System.Text;

namespace TadweenMobile.Services
{
    public interface INavigationService
    {
        Task NavigateToAsync(string route);

        Task GoBackAsync();
    }
}
