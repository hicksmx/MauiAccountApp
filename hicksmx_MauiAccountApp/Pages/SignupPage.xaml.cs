using Microsoft.Maui.Controls;
using System.Text.RegularExpressions;

namespace hicksmx_MauiAccountApp.Pages
{
    public partial class SignupPage : ContentPage
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private void ClearAllErrors()
        {
            ErrorLabel.IsVisible = false;
            UsernameErrorLabel.IsVisible = false;
            EmailErrorLabel.IsVisible = false;
            PasswordErrorLabel.IsVisible = false;
            ConfirmPasswordErrorLabel.IsVisible = false;
        }

        private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            // Clear the specific field error when user types
            if (sender == UsernameEntry)
            {
                UsernameErrorLabel.IsVisible = false;
            }
            else if (sender == EmailEntry)
            {
                EmailErrorLabel.IsVisible = false;
            }
            else if (sender == PasswordEntry)
            {
                PasswordErrorLabel.IsVisible = false;
            }
            else if (sender == ConfirmPasswordEntry)
            {
                ConfirmPasswordErrorLabel.IsVisible = false;
            }

            ErrorLabel.IsVisible = false;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Simple regex for email validation
                return Regex.IsMatch(email,
                    @"^[^\s@]+@[^\s@]+\.[^\s@]+$",
                    RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            ClearAllErrors();

            var username = UsernameEntry.Text?.Trim();
            var email = EmailEntry.Text?.Trim();
            var password = PasswordEntry.Text;
            var confirm = ConfirmPasswordEntry.Text;

            var hasError = false;

            if (string.IsNullOrEmpty(username))
            {
                UsernameErrorLabel.Text = "Username is required.";
                UsernameErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (string.IsNullOrEmpty(email))
            {
                EmailErrorLabel.Text = "Email is required.";
                EmailErrorLabel.IsVisible = true;
                hasError = true;
            }
            else if (!IsValidEmail(email))
            {
                EmailErrorLabel.Text = "Please enter a valid email address.";
                EmailErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (string.IsNullOrEmpty(password))
            {
                PasswordErrorLabel.Text = "Password is required.";
                PasswordErrorLabel.IsVisible = true;
                hasError = true;
            }
            else if (password.Length < 6)
            {
                PasswordErrorLabel.Text = "Password must be at least 6 characters.";
                PasswordErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (string.IsNullOrEmpty(confirm))
            {
                ConfirmPasswordErrorLabel.Text = "Please confirm your password.";
                ConfirmPasswordErrorLabel.IsVisible = true;
                hasError = true;
            }
            else if (password != confirm)
            {
                ConfirmPasswordErrorLabel.Text = "Passwords do not match.";
                ConfirmPasswordErrorLabel.IsVisible = true;
                hasError = true;
            }

            if (hasError)
            {
                ErrorLabel.Text = "Please fix the errors above and try again.";
                ErrorLabel.IsVisible = true;
                return;
            }

            // Navigate to profile page with query parameters (do not include password)
            // Use absolute Shell route (double slash) to avoid relative routing exception
            var route = $"//profile?username={Uri.EscapeDataString(username)}&email={Uri.EscapeDataString(email)}";
            await Shell.Current.GoToAsync(route);
        }
    }
}
