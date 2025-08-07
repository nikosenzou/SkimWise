using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace ResultsGenerator.Models
{
    public class ModelParameters : INotifyPropertyChanged
    {
        private float _temperature = 1.0f;
        private float _topP = 1.0f;
        private int _maxOutputTokens = 4096;
        private string _responseFormat = "json_object";
        
        public float Temperature
        {
            get => _temperature;
            set
            {
                if (_temperature != value)
                {
                    _temperature = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public float TopP
        {
            get => _topP;
            set
            {
                if (_topP != value)
                {
                    _topP = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public int MaxOutputTokens
        {
            get => _maxOutputTokens;
            set
            {
                if (_maxOutputTokens != value)
                {
                    _maxOutputTokens = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public string ResponseFormat
        {
            get => _responseFormat;
            set
            {
                if (_responseFormat != value)
                {
                    _responseFormat = value;
                    OnPropertyChanged();
                }
            }
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        // Save parameters to file
        public async Task SaveAsync()
        {
            try
            {
                string appDataPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ResultsGenerator");
                
                // Create directory if it doesn't exist
                if (!Directory.Exists(appDataPath))
                {
                    Directory.CreateDirectory(appDataPath);
                }
                
                string filePath = Path.Combine(appDataPath, "ModelParameters.json");
                string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                // Log error or handle it as needed
                System.Diagnostics.Debug.WriteLine($"Error saving model parameters: {ex.Message}");
            }
        }
        
        // Load parameters from file
        public static async Task<ModelParameters> LoadAsync()
        {
            try
            {
                string appDataPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ResultsGenerator");
                string filePath = Path.Combine(appDataPath, "ModelParameters.json");
                
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var parameters = JsonSerializer.Deserialize<ModelParameters>(json);
                    return parameters ?? new ModelParameters();
                }
            }
            catch (Exception ex)
            {
                // Log error or handle it as needed
                System.Diagnostics.Debug.WriteLine($"Error loading model parameters: {ex.Message}");
            }
            
            return new ModelParameters(); // Return default parameters if loading fails
        }
    }
} 