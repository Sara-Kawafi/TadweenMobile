using Microsoft.Extensions.Logging;
using TadweenMobile.Services;
using TadweenMobile.ViewModels;

namespace TadweenMobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    // Added custom fonts
                    fonts.AddFont("Fraunces-Regular.ttf", "Fraunces");
                    fonts.AddFont("PlusJakartaSans-Regular.ttf", "PlusJakartaSans");

                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Navigation dependency injection
            builder.Services.AddSingleton<
                INavigationService, 
                ShellNavigationService>();
            builder.Services.AddSingleton<NotesService>();
            builder.Services.AddSingleton<TasksService>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<NoteEditorViewModel>();
            builder.Services.AddTransient<NotesViewModel>();
            builder.Services.AddTransient<TasksViewModel>();
            builder.Services.AddTransient<TaskEditorViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
