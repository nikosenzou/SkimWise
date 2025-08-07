using System;
using System.Diagnostics;
using System.Windows;

namespace ResultsGenerator.Views
{
    public partial class ConfigureOpenAiKeyDialog : Window
    {
        public string EnteredApiKey { get; private set; }

        public ConfigureOpenAiKeyDialog(string currentApiKey = null)
        {
            InitializeComponent();

            // Pre-fill the API key if it exists
            if (!string.IsNullOrEmpty(currentApiKey))
            {
                ApiKeyPasswordBox.Password = currentApiKey;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ApiKeyPasswordBox.Password))
            {
                MessageBox.Show("Please enter an API key.", "API Key Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                ApiKeyPasswordBox.Focus();
                return;
            }

            EnteredApiKey = ApiKeyPasswordBox.Password;
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void OpenAiApiKeysLink_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://platform.openai.com/api-keys",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening link: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
} 