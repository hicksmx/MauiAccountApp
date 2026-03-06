using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using System.ComponentModel;

namespace hicksmx_MauiAccountApp.Pages
{
    [QueryProperty(nameof(Username), "username")]
    [QueryProperty(nameof(Email), "email")]
    public partial class ProfilePage : ContentPage, INotifyPropertyChanged
    {
        private string username;
        private string email;

        public string Username
        {
            get => username;
            set
            {
                username = value;
                OnPropertyChanged();
                UsernameLabel.Text = username;
            }
        }

        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
                EmailLabel.Text = email;
            }
        }

        public ProfilePage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private async void OnSignOutClicked(object sender, EventArgs e)
        {
            // Navigate back to signup using absolute route (double slash)
            await Shell.Current.GoToAsync("//signup");
        }
    }
}
