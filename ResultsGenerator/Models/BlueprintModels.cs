using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ResultsGenerator.Models
{
    public class BlueprintQuestion : INotifyPropertyChanged
    {
        private int _questionNumber;
        private int _marks;
        private string _subjectId;
        private string _exerciseTypeId;
        private string _subjectName;
        private string _exerciseTypeName;
        private string _promptText;

        public int QuestionNumber
        {
            get => _questionNumber;
            set
            {
                if (_questionNumber != value)
                {
                    _questionNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Marks
        {
            get => _marks;
            set
            {
                if (_marks != value)
                {
                    _marks = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SubjectId
        {
            get => _subjectId;
            set
            {
                if (_subjectId != value)
                {
                    _subjectId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ExerciseTypeId
        {
            get => _exerciseTypeId;
            set
            {
                if (_exerciseTypeId != value)
                {
                    _exerciseTypeId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SubjectName
        {
            get => _subjectName;
            set
            {
                if (_subjectName != value)
                {
                    _subjectName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ExerciseTypeName
        {
            get => _exerciseTypeName;
            set
            {
                if (_exerciseTypeName != value)
                {
                    _exerciseTypeName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PromptText
        {
            get => _promptText;
            set
            {
                if (_promptText != value)
                {
                    _promptText = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Blueprint
    {
        public List<BlueprintQuestion> Questions { get; set; } = new List<BlueprintQuestion>();
    }
} 