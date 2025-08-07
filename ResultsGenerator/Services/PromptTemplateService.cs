using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ResultsGenerator.Models;
using System.Windows;

namespace ResultsGenerator.Services
{
    public class PromptTemplateService
    {
        private readonly string _subjectsFilePath;
        private readonly string _exerciseTypesFilePath;
        private readonly string _promptTemplatesFilePath;

        public PromptTemplateService()
        {
            string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ResultsGenerator");
            
            if (!Directory.Exists(appDataFolder))
            {
                Directory.CreateDirectory(appDataFolder);
            }

            _subjectsFilePath = Path.Combine(appDataFolder, "subjects.csv");
            _exerciseTypesFilePath = Path.Combine(appDataFolder, "exerciseTypes.csv");
            _promptTemplatesFilePath = Path.Combine(appDataFolder, "promptTemplates.csv");
        }

        public Task<ObservableCollection<Subject>> LoadSubjectsAsync()
        {
            return Task.Run(() => LoadSubjects());
        }
        
        private ObservableCollection<Subject> LoadSubjects()
        {
            var subjects = new ObservableCollection<Subject>();
            
            try
            {
                // Load subjects
                if (File.Exists(_subjectsFilePath))
                {
                    var subjectLines = File.ReadAllLines(_subjectsFilePath);
                    foreach (var line in subjectLines.Skip(1)) // Skip header
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var parts = line.Split(',');
                            if (parts.Length >= 2)
                            {
                                var subject = new Subject
                                {
                                    Id = parts[0],
                                    Name = parts[1]
                                };
                                subjects.Add(subject);
                            }
                        }
                    }
                }
                
                // Load exercise types
                if (File.Exists(_exerciseTypesFilePath))
                {
                    var exerciseTypeLines = File.ReadAllLines(_exerciseTypesFilePath);
                    foreach (var line in exerciseTypeLines.Skip(1)) // Skip header
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var parts = line.Split(',');
                            if (parts.Length >= 3)
                            {
                                var exerciseType = new ExerciseType
                                {
                                    Id = parts[0],
                                    Name = parts[1],
                                    SubjectId = parts[2]
                                };
                                
                                var subject = subjects.FirstOrDefault(s => s.Id == exerciseType.SubjectId);
                                if (subject != null)
                                {
                                    subject.ExerciseTypes.Add(exerciseType);
                                }
                            }
                        }
                    }
                }
                
                // Load prompt templates
                if (File.Exists(_promptTemplatesFilePath))
                {
                    var promptTemplateLines = File.ReadAllLines(_promptTemplatesFilePath);
                    foreach (var line in promptTemplateLines.Skip(1)) // Skip header
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            // Use custom parsing to handle commas within the prompt text
                            var parts = ParseCsvLine(line);
                            if (parts.Length >= 3)
                            {
                                var subjectId = parts[0];
                                var exerciseTypeId = parts[1];
                                var promptText = parts[2];
                                
                                var subject = subjects.FirstOrDefault(s => s.Id == subjectId);
                                if (subject != null)
                                {
                                    var exerciseType = subject.ExerciseTypes.FirstOrDefault(e => e.Id == exerciseTypeId);
                                    if (exerciseType != null)
                                    {
                                        exerciseType.PromptText = promptText;
                                    }
                                }
                            }
                        }
                    }
                }
                
                // If no subjects exist, create default ones
                if (subjects.Count == 0)
                {
                    var englishSubject = new Subject("English");
                    var mathSubject = new Subject("Mathematics");
                    
                    englishSubject.ExerciseTypes.Add(new ExerciseType("Grammar", englishSubject.Id));
                    englishSubject.ExerciseTypes.Add(new ExerciseType("Free Writing", englishSubject.Id));
                    
                    mathSubject.ExerciseTypes.Add(new ExerciseType("Algebra", mathSubject.Id));
                    mathSubject.ExerciseTypes.Add(new ExerciseType("Geometry", mathSubject.Id));
                    
                    subjects.Add(englishSubject);
                    subjects.Add(mathSubject);
                    
                    // Save these default subjects
                    SaveSubjects(subjects);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
            return subjects;
        }
        
        public Task SaveSubjectsAsync(IEnumerable<Subject> subjects)
        {
            return Task.Run(() => SaveSubjects(subjects));
        }
        
        private void SaveSubjects(IEnumerable<Subject> subjects)
        {
            try
            {
                // Save subjects
                var subjectLines = new List<string>
                {
                    "Id,Name" // Header
                };
                
                foreach (var subject in subjects)
                {
                    subjectLines.Add($"{subject.Id},{subject.Name}");
                }
                
                File.WriteAllLines(_subjectsFilePath, subjectLines);
                
                // Save exercise types
                var exerciseTypeLines = new List<string>
                {
                    "Id,Name,SubjectId" // Header
                };
                
                foreach (var subject in subjects)
                {
                    foreach (var exerciseType in subject.ExerciseTypes)
                    {
                        exerciseTypeLines.Add($"{exerciseType.Id},{exerciseType.Name},{exerciseType.SubjectId}");
                    }
                }
                
                File.WriteAllLines(_exerciseTypesFilePath, exerciseTypeLines);
                
                // Save prompt templates
                var promptTemplateLines = new List<string>
                {
                    "SubjectId,ExerciseTypeId,PromptText" // Header
                };
                
                foreach (var subject in subjects)
                {
                    foreach (var exerciseType in subject.ExerciseTypes)
                    {
                        if (!string.IsNullOrWhiteSpace(exerciseType.PromptText))
                        {
                            // Escape commas in the prompt text
                            var escapedPromptText = $"\"{exerciseType.PromptText.Replace("\"", "\"\"")}\"";
                            promptTemplateLines.Add($"{subject.Id},{exerciseType.Id},{escapedPromptText}");
                        }
                    }
                }
                
                File.WriteAllLines(_promptTemplatesFilePath, promptTemplateLines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving subjects: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        public async Task SavePromptTemplateAsync(Subject subject, ExerciseType exerciseType, string promptText)
        {
            try
            {
                // Update the prompt text in the exercise type
                exerciseType.PromptText = promptText;
                
                // Load all subjects to update the specific one
                var subjects = await LoadSubjectsAsync();
                var existingSubject = subjects.FirstOrDefault(s => s.Id == subject.Id);
                
                if (existingSubject != null)
                {
                    var existingExerciseType = existingSubject.ExerciseTypes.FirstOrDefault(e => e.Id == exerciseType.Id);
                    if (existingExerciseType != null)
                    {
                        existingExerciseType.PromptText = promptText;
                    }
                }
                
                // Save all subjects back to file
                await SaveSubjectsAsync(subjects);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving prompt template: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private string[] ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            StringBuilder field = new StringBuilder();
            
            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }
            
            // Add the last field
            result.Add(field.ToString());
            
            return result.ToArray();
        }
    }
} 