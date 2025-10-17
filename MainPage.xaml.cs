namespace Shaunebu.MAUI.SessionManager.Client
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;


            SessionManager.Instance.SessionDuration = TimeSpan.FromMinutes(4);
            SessionManager.Instance.AlertBeforeExpiration = TimeSpan.FromMinutes(2);
            await SessionManager.Instance.StartTrackSessionAsync();
            
            
            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
