using System;
using System.Collections.Generic;
using System.Text;

namespace TadweenMobile.Services;

    public class ShellNavigationService : INavigationService
    {
        private bool _isNavigating;

        public async Task NavigateToAsync(string route)
        {
            if (_isNavigating)
                return;

            try
            {
                _isNavigating = true;

                await Shell.Current.GoToAsync(route);
            }
            finally
            {
                _isNavigating = false;
            }
        }

        public async Task GoBackAsync()
        {
            if (_isNavigating)
                return;

            try
            {
                _isNavigating = true;

                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                _isNavigating = false;
            }
        }
    }

