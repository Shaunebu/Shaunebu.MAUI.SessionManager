namespace Shaunebu.MAUI.SessionManager.Client
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            SessionManager.Instance.SessionExpired += OnSessionExpired;
            SessionManager.Instance.SessionAlert += OnSessionAlert;
        }


        private void OnSessionExpired(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Your session has expired");
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("Alert", "Your session has expired", "OK");
            });
        }

        private void OnSessionAlert(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("Your session will expire in 1 minute");
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("Warning", "Your session will expire in 1 minute.", "OK");
            });
        }
    }
}
