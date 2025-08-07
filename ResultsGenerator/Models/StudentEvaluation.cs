using System;
using System.Text.Json.Serialization;

namespace ResultsGenerator.Models
{
    public class StudentEvaluation
    {
        [JsonPropertyName("StudentName")]
        public string StudentName { get; set; }
        
        [JsonPropertyName("Feedback")]
        public string Feedback { get; set; }
        
        [JsonPropertyName("Marks")]
        public string Marks { get; set; }
    }
} 