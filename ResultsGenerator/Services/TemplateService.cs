using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ResultsGenerator.Models;

namespace ResultsGenerator.Services
{
    public interface ITemplateService
    {
        Task<List<InstructionTemplate>> LoadTemplatesAsync();
        Task SaveTemplateAsync(InstructionTemplate template);
        Task<string> GetTemplatesFolderPath();
    }

    public class TemplateService : ITemplateService
    {
        private readonly string _templatesFolderPath;
        private const string TemplatesFolderName = "Templates";

        public TemplateService()
        {
            // Set up templates folder in application data
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _templatesFolderPath = Path.Combine(appDataPath, "ResultsGenerator", TemplatesFolderName);
            
            // Create directory if it doesn't exist
            if (!Directory.Exists(_templatesFolderPath))
            {
                Directory.CreateDirectory(_templatesFolderPath);
            }
        }

        public async Task<List<InstructionTemplate>> LoadTemplatesAsync()
        {
            return await Task.Run(() =>
            {
                var templates = new List<InstructionTemplate>();
                
                if (!Directory.Exists(_templatesFolderPath))
                {
                    return templates;
                }

                foreach (var file in Directory.GetFiles(_templatesFolderPath, "*.txt"))
                {
                    try
                    {
                        var name = Path.GetFileNameWithoutExtension(file);
                        var content = File.ReadAllText(file);
                        templates.Add(new InstructionTemplate(name, content));
                    }
                    catch (Exception)
                    {
                        // Skip files that cannot be read
                        continue;
                    }
                }

                return templates;
            });
        }

        public async Task SaveTemplateAsync(InstructionTemplate template)
        {
            await Task.Run(() =>
            {
                if (string.IsNullOrWhiteSpace(template.Name))
                {
                    throw new ArgumentException("Template name cannot be empty", nameof(template.Name));
                }

                // Sanitize filename
                var sanitizedName = string.Join("_", template.Name.Split(Path.GetInvalidFileNameChars()));
                var filePath = Path.Combine(_templatesFolderPath, sanitizedName + ".txt");
                
                File.WriteAllText(filePath, template.Content);
            });
        }

        public Task<string> GetTemplatesFolderPath()
        {
            return Task.FromResult(_templatesFolderPath);
        }
    }
} 