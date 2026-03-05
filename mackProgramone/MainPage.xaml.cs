namespace mackProgramone
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();   
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProfilePage());
        }

        private async void OnTipClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Helpful Tip",
                "Stay organized and manage your time wisely!",
                "OK");
        }
    }
}