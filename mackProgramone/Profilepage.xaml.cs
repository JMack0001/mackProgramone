namespace mackProgramone
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();   
        }

        private async void OnCheerClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Cheer!", "Go Golden Rams! ", "OK");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}