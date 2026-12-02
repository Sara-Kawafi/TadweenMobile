using TadweenMobile.Constants;

namespace TadweenMobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register secondary pages
            Routing.RegisterRoute(
                AppRoutes.Login,
                typeof(Views.LoginPage));

            Routing.RegisterRoute(
                AppRoutes.Register,
                typeof(Views.RegisterPage));

            Routing.RegisterRoute(
                AppRoutes.NoteEditor,
                typeof(Views.NoteEditorPage));

            Routing.RegisterRoute(
                AppRoutes.TaskEditor,
                typeof(Views.TaskEditorPage));
        }
    }

}

