namespace Lucid_Rhythms
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnPlayClicked(object? sender, EventArgs e)
        {
            // Placeholder for playing rhythm
            await DisplayAlert("Rhythm", "Playing Lucid Rhythm by Mirko Ruta", "OK");
        }
    }
}
