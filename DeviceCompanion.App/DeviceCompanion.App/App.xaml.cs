namespace DeviceCompanion.App
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            bool isDark = Preferences.Default.Get("IsDarkMode", false);
            UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;

            string launchTime = DateTime.Now.ToString("MMM dd, yyyy - hh:mm tt");
            Preferences.Default.Set("LastLaunch", launchTime);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage());
        }
    }
}