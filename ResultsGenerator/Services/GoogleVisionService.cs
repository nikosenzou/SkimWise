using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Google.Cloud.Vision.V1;
using System.Collections.Generic;

namespace ResultsGenerator.Services
{
    public interface IGoogleVisionService
    {
        Task<string> ExtractTextFromImageAsync(byte[] imageData);
        Task<string> ExtractTextFromImageAsync(string imagePath);
        void ConfigureCredentials(string credentialsPath);
        bool IsConfigured { get; }
    }

    public class GoogleVisionService : IGoogleVisionService
    {
        private string _credentialsPath;
        
        public bool IsConfigured => !string.IsNullOrEmpty(_credentialsPath);

        public GoogleVisionService()
        {
            // Default constructor
        }

        public void ConfigureCredentials(string credentialsPath)
        {
            if (string.IsNullOrWhiteSpace(credentialsPath))
                throw new ArgumentException("Credentials path cannot be empty", nameof(credentialsPath));

            if (!File.Exists(credentialsPath))
                throw new FileNotFoundException("Google Vision API credentials file not found", credentialsPath);

            try
            {
                // Simply set the environment variable exactly like in the working sample
                _credentialsPath = credentialsPath;
                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialsPath);
                
                // Test if credentials work by attempting to create a client and make a simple request
                var client = ImageAnnotatorClient.Create();
                // Just create the client to test initialization - no need to make an actual API call
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error configuring Google Vision API credentials: {ex.Message}", 
                    "Google Vision API Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
                
                _credentialsPath = null;
                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", null);
                throw;
            }
        }

        public async Task<string> ExtractTextFromImageAsync(byte[] imageData)
        {
            if (!IsConfigured)
            {
                var defaultCredentialsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ResultsGenerator",
                    "google-credentials.json");

                if (File.Exists(defaultCredentialsPath))
                {
                    try
                    {
                        ConfigureCredentials(defaultCredentialsPath);
                    }
                    catch
                    {
                        throw new InvalidOperationException("Failed to load default Google Vision API credentials. Please configure credentials manually.");
                    }
                }
                else
                {
                    throw new InvalidOperationException("Google Vision API credentials not configured. Please set credentials path first.");
                }
            }

            try
            {
                // Exactly like your working sample
                var client = ImageAnnotatorClient.Create();
                var image = Image.FromBytes(imageData);
                var response = await client.DetectTextAsync(image);

                return ProcessAnnotations(response);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error extracting text: {ex.Message}", 
                    "Google Vision API Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
                return string.Empty;
            }
        }

        public async Task<string> ExtractTextFromImageAsync(string imagePath)
        {
            if (!File.Exists(imagePath))
                throw new FileNotFoundException("Image file not found", imagePath);

            try
            {
                // Direct implementation similar to your working sample
                var client = ImageAnnotatorClient.Create();
                var image = Image.FromFile(imagePath);
                var response = await client.DetectTextAsync(image);
                
                return ProcessAnnotations(response);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error extracting text: {ex.Message}", "Google Vision API Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return string.Empty;
            }
        }

        private string ProcessAnnotations(IReadOnlyList<EntityAnnotation> annotations)
        {
            if (annotations == null || annotations.Count == 0)
                return string.Empty;

            string extractedText = "";
            foreach (var annotation in annotations)
            {
                extractedText += annotation.Description + "\n";
            }
            return extractedText;
        }
    }
} 