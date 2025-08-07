using System.Text.Json.Serialization;

namespace ResultsGenerator.Models
{
    public class AnalysisResponse
    {
        [JsonPropertyName("grade")]
        public string Grade { get; set; }

        [JsonPropertyName("feedback")]
        public string Feedback { get; set; }

        [JsonPropertyName("score")]
        public double Score { get; set; }

        [JsonPropertyName("error")]
        public string Error { get; set; }
    }
} 