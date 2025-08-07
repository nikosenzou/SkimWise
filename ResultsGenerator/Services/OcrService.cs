using System;
using System.IO;
using System.Threading.Tasks;
using IronOcr;
using OpenAI;
using OpenAI.Chat;
using System.Text.Json;

namespace ResultsGenerator.Services
{
    public class OcrService
    {
        /*private readonly IOpenAIService _openAIService;
        private string _configuredApiKey;
        private readonly IProgress<string> _progress;

        public OcrService(IOpenAIService openAIService, IProgress<string> progress = null)
        {
            _openAIService = openAIService ?? throw new ArgumentNullException(nameof(openAIService));
            _progress = progress;
        }

        public void ConfigureOpenAI(string apiKey)
        {
            if (string.IsNullOrEmpty(apiKey))
                throw new ArgumentException("API key cannot be null or empty", nameof(apiKey));

            _configuredApiKey = apiKey;
            _openAIService.Configure(apiKey);
        }

        public async Task<string> ExtractTextFromImage(byte[] imageData)
        {
            try
            {
                _progress?.Report("Starting OCR text extraction...");
                
                return await Task.Run(() => 
                {
                    var ocr = new IronTesseract();
                    using var input = new OcrInput();
                    input.AddDocument(new MemoryStream(imageData));
                    var result = ocr.Read(input);
                    
                    _progress?.Report("OCR text extraction completed.");
                    return result.Text;
                });
            }
            catch (Exception ex)
            {
                var errorMessage = $"Error extracting text from image: {ex.Message}";
                _progress?.Report(errorMessage);
                throw new Exception(errorMessage, ex);
            }
        }

        public async Task<string> ProcessImageWithOpenAI(byte[] imageData, string apiKey = null, bool useStreaming = false)
        {
            try
            {
                string keyToUse = apiKey ?? _configuredApiKey;
                
                if (string.IsNullOrEmpty(keyToUse))
                {
                    throw new InvalidOperationException("OpenAI API key not configured. Please call ConfigureOpenAI() first or provide an API key.");
                }

                _progress?.Report("Starting OpenAI image analysis...");

                string result;
                if (useStreaming)
                {
                    result = await _openAIService.AnalyzeImageStreaming(imageData, keyToUse, _progress);
                }
                else
                {
                    result = await _openAIService.AnalyzeImage(imageData, keyToUse);
                }

                _progress?.Report("OpenAI image analysis completed.");

                // Validate JSON response
                try
                {
                    using var doc = JsonDocument.Parse(result);
                    if (!doc.RootElement.TryGetProperty("grade", out _) ||
                        !doc.RootElement.TryGetProperty("score", out _) ||
                        !doc.RootElement.TryGetProperty("feedback", out _))
                    {
                        throw new JsonException("Response missing required fields");
                    }
                }
                catch (JsonException ex)
                {
                    throw new Exception("Invalid response format from OpenAI", ex);
                }

                return result;
            }
            catch (OpenAIServiceException ex)
            {
                var errorMessage = $"OpenAI Service Error: {ex.Message}";
                _progress?.Report(errorMessage);
                throw;
            }
            catch (Exception ex)
            {
                var errorMessage = $"Unexpected error while analyzing image: {ex.Message}";
                _progress?.Report(errorMessage);
                throw;
            }
        }*/
    }
} 