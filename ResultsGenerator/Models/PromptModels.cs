using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ResultsGenerator.Models
{
    public class Subject
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public ObservableCollection<ExerciseType> ExerciseTypes { get; set; }

        public Subject()
        {
            Id = Guid.NewGuid().ToString();
            ExerciseTypes = new ObservableCollection<ExerciseType>();
        }

        public Subject(string name) : this()
        {
            Name = name;
        }
    }

    public class ExerciseType
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string SubjectId { get; set; }
        public string PromptText { get; set; }

        public ExerciseType()
        {
            Id = Guid.NewGuid().ToString();
        }

        public ExerciseType(string name, string subjectId) : this()
        {
            Name = name;
            SubjectId = subjectId;
            PromptText = string.Empty;
        }
    }

    public class PromptTemplate
    {
        public string SubjectId { get; set; }
        public string ExerciseTypeId { get; set; }
        public string PromptText { get; set; }

        public PromptTemplate()
        {
        }

        public PromptTemplate(string subjectId, string exerciseTypeId, string promptText)
        {
            SubjectId = subjectId;
            ExerciseTypeId = exerciseTypeId;
            PromptText = promptText;
        }
    }
} 