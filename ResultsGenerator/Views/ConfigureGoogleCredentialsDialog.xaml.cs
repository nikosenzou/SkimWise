using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace ResultsGenerator.Views
{
    public partial class ConfigureGoogleCredentialsDialog : Window
    {
        public string SelectedCredentialsPath { get; private set; }

        public ConfigureGoogleCredentialsDialog(string currentPath = null)
        {
            InitializeComponent();
            
            if (!string.IsNullOrEmpty(currentPath))
            {
                CredentialsPath.Text = currentPath;
            }
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Select Google Cloud Vision API Credentials JSON File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                CredentialsPath.Text = openFileDialog.FileName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CredentialsPath.Text))
            {
                MessageBox.Show("Please select a credentials file.", "Credentials Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!File.Exists(CredentialsPath.Text))
            {
                MessageBox.Show("The selected file does not exist.", "Invalid File", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Simple validation to check if it's a JSON file
                string content = File.ReadAllText(CredentialsPath.Text);
                if (!content.Contains("\"type\":") || !content.Contains("\"project_id\":"))
                {
                    MessageBox.Show("The selected file does not appear to be a valid Google credentials JSON file.", 
                        "Invalid Credentials", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                SelectedCredentialsPath = CredentialsPath.Text;
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading credentials file: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
} 