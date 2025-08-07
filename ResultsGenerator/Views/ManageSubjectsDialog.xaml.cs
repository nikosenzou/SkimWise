using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ResultsGenerator.Models;
using ResultsGenerator.Services;

namespace ResultsGenerator.Views
{
    public partial class ManageSubjectsDialog : Window
    {
        private readonly PromptTemplateService _promptTemplateService;
        private ObservableCollection<Subject> _subjects;
        private Subject _selectedSubject;
        private ExerciseType _selectedExerciseType;
        private bool _hasChanges = false;
        
        // UI element references
        private ListBox _subjectsList;
        private ListBox _exerciseTypesList;
        private TextBox _newSubjectNameTextBox;
        private TextBox _newExerciseTypeNameTextBox;
        private bool _updatingUI = false;
        
        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set
            {
                _subjects = value;
                if (_subjectsList != null && !_updatingUI)
                {
                    _updatingUI = true;
                    _subjectsList.ItemsSource = _subjects;
                    _updatingUI = false;
                }
            }
        }
        
        public Subject SelectedSubject
        {
            get => _selectedSubject;
            set
            {
                if (_selectedSubject == value) return;
                
                _selectedSubject = value;
                if (_subjectsList != null && !_updatingUI)
                {
                    _updatingUI = true;
                    _subjectsList.SelectedItem = value;
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.ItemsSource = value?.ExerciseTypes;
                    _updatingUI = false;
                }
            }
        }
        
        public ExerciseType SelectedExerciseType
        {
            get => _selectedExerciseType;
            set
            {
                if (_selectedExerciseType == value) return;
                
                _selectedExerciseType = value;
                if (_exerciseTypesList != null && !_updatingUI)
                {
                    _updatingUI = true;
                    _exerciseTypesList.SelectedItem = value;
                    _updatingUI = false;
                }
            }
        }
        
        public ManageSubjectsDialog(PromptTemplateService promptTemplateService, ObservableCollection<Subject> subjects)
        {
            InitializeComponent();
            
            // Get references to UI elements
            _subjectsList = (ListBox)FindName("SubjectsList");
            _exerciseTypesList = (ListBox)FindName("ExerciseTypesList");
            _newSubjectNameTextBox = (TextBox)FindName("NewSubjectNameTextBox");
            _newExerciseTypeNameTextBox = (TextBox)FindName("NewExerciseTypeNameTextBox");
            
            _promptTemplateService = promptTemplateService;
            
            // Create a deep copy of the subjects collection
            _subjects = new ObservableCollection<Subject>();
            foreach (var subject in subjects)
            {
                var newSubject = new Subject
                {
                    Id = subject.Id,
                    Name = subject.Name
                };
                
                foreach (var exerciseType in subject.ExerciseTypes)
                {
                    newSubject.ExerciseTypes.Add(new ExerciseType
                    {
                        Id = exerciseType.Id,
                        Name = exerciseType.Name,
                        SubjectId = exerciseType.SubjectId,
                        PromptText = exerciseType.PromptText
                    });
                }
                
                _subjects.Add(newSubject);
            }
            
            DataContext = this;
            
            // Set initial selection
            if (_subjectsList != null)
                _subjectsList.ItemsSource = _subjects;
                
            if (_subjects.Count > 0)
            {
                _selectedSubject = _subjects[0];
                if (_subjectsList != null)
                    _subjectsList.SelectedItem = _selectedSubject;
                
                if (_exerciseTypesList != null)
                    _exerciseTypesList.ItemsSource = _selectedSubject?.ExerciseTypes;
                
                if (_selectedSubject?.ExerciseTypes.Count > 0)
                {
                    _selectedExerciseType = _selectedSubject.ExerciseTypes[0];
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.SelectedItem = _selectedExerciseType;
                }
            }
        }
        
        private void SubjectsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_updatingUI) return;
            
            if (_subjectsList != null && _subjectsList.SelectedItem != null)
            {
                _updatingUI = true;
                _selectedSubject = _subjectsList.SelectedItem as Subject;
                
                if (_exerciseTypesList != null)
                    _exerciseTypesList.ItemsSource = _selectedSubject?.ExerciseTypes;
                
                if (_selectedSubject?.ExerciseTypes.Count > 0)
                {
                    _selectedExerciseType = _selectedSubject.ExerciseTypes[0];
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.SelectedItem = _selectedExerciseType;
                }
                else
                {
                    _selectedExerciseType = null;
                }
                _updatingUI = false;
            }
        }
        
        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            if (_newSubjectNameTextBox == null) return;
            
            string subjectName = _newSubjectNameTextBox.Text?.Trim();
            
            if (string.IsNullOrWhiteSpace(subjectName))
            {
                MessageBox.Show("Please enter a subject name.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Check if subject with same name already exists
            if (Subjects.Any(s => s.Name.Equals(subjectName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A subject with this name already exists.", "Duplicate Subject", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var newSubject = new Subject(subjectName);
            Subjects.Add(newSubject);
            
            _updatingUI = true;
            _selectedSubject = newSubject;
            if (_subjectsList != null)
                _subjectsList.SelectedItem = newSubject;
            if (_exerciseTypesList != null)
                _exerciseTypesList.ItemsSource = newSubject.ExerciseTypes;
            _updatingUI = false;
            
            _newSubjectNameTextBox.Clear();
            _hasChanges = true;
        }
        
        private void EditSubject_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSubject == null)
            {
                MessageBox.Show("Please select a subject to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Create and configure the dialog
            var dialog = new InputDialog("Edit Subject", "Enter new subject name:", _selectedSubject.Name);
            dialog.Owner = this;
            
            // Show dialog and process result
            if (dialog.ShowDialog() == true)
            {
                string newName = dialog.InputText?.Trim();
                
                if (string.IsNullOrWhiteSpace(newName))
                {
                    MessageBox.Show("Subject name cannot be empty.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Check if another subject with same name already exists
                if (Subjects.Any(s => s != _selectedSubject && s.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("A subject with this name already exists.", "Duplicate Subject", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Update the name
                _selectedSubject.Name = newName;
                
                // Refresh the list
                if (_subjectsList != null)
                    _subjectsList.Items.Refresh();
                _hasChanges = true;
            }
        }
        
        private void DeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSubject == null)
            {
                MessageBox.Show("Please select a subject to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var result = MessageBox.Show($"Are you sure you want to delete the subject '{_selectedSubject.Name}' and all its exercise types?", 
                "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
            if (result == MessageBoxResult.Yes)
            {
                int index = Subjects.IndexOf(_selectedSubject);
                Subjects.Remove(_selectedSubject);
                
                _updatingUI = true;
                // Select another subject if available
                if (Subjects.Count > 0)
                {
                    if (index >= Subjects.Count)
                    {
                        index = Subjects.Count - 1;
                    }
                    
                    _selectedSubject = Subjects[index];
                    if (_subjectsList != null)
                        _subjectsList.SelectedItem = _selectedSubject;
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.ItemsSource = _selectedSubject.ExerciseTypes;
                }
                else
                {
                    _selectedSubject = null;
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.ItemsSource = null;
                }
                _updatingUI = false;
                
                _hasChanges = true;
            }
        }
        
        private void AddExerciseType_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSubject == null)
            {
                MessageBox.Show("Please select a subject first.", "Subject Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (_newExerciseTypeNameTextBox == null) return;
            
            string typeName = _newExerciseTypeNameTextBox.Text?.Trim();
            
            if (string.IsNullOrWhiteSpace(typeName))
            {
                MessageBox.Show("Please enter an exercise type name.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Check if exercise type with same name already exists for this subject
            if (_selectedSubject.ExerciseTypes.Any(et => et.Name.Equals(typeName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("An exercise type with this name already exists for this subject.", "Duplicate Exercise Type", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var newExerciseType = new ExerciseType(typeName, _selectedSubject.Id);
            _selectedSubject.ExerciseTypes.Add(newExerciseType);
            
            _updatingUI = true;
            _selectedExerciseType = newExerciseType;
            if (_exerciseTypesList != null)
                _exerciseTypesList.SelectedItem = newExerciseType;
            _updatingUI = false;
            
            _newExerciseTypeNameTextBox.Clear();
            _hasChanges = true;
        }
        
        private void EditExerciseType_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedExerciseType == null)
            {
                MessageBox.Show("Please select an exercise type to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Create and configure the dialog
            var dialog = new InputDialog("Edit Exercise Type", "Enter new exercise type name:", _selectedExerciseType.Name);
            dialog.Owner = this;
            
            // Show dialog and process result
            if (dialog.ShowDialog() == true)
            {
                string newName = dialog.InputText?.Trim();
                
                if (string.IsNullOrWhiteSpace(newName))
                {
                    MessageBox.Show("Exercise type name cannot be empty.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Check if another exercise type with same name already exists for this subject
                if (_selectedSubject.ExerciseTypes.Any(et => et != _selectedExerciseType && et.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("An exercise type with this name already exists for this subject.", "Duplicate Exercise Type", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                
                // Update the name
                _selectedExerciseType.Name = newName;
                
                // Refresh the list
                if (_exerciseTypesList != null)
                    _exerciseTypesList.Items.Refresh();
                _hasChanges = true;
            }
        }
        
        private void DeleteExerciseType_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedExerciseType == null)
            {
                MessageBox.Show("Please select an exercise type to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var result = MessageBox.Show($"Are you sure you want to delete the exercise type '{_selectedExerciseType.Name}'? Any associated prompt templates will also be deleted.", 
                "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
            if (result == MessageBoxResult.Yes)
            {
                int index = _selectedSubject.ExerciseTypes.IndexOf(_selectedExerciseType);
                _selectedSubject.ExerciseTypes.Remove(_selectedExerciseType);
                
                _updatingUI = true;
                // Select another exercise type if available
                if (_selectedSubject.ExerciseTypes.Count > 0)
                {
                    if (index >= _selectedSubject.ExerciseTypes.Count)
                    {
                        index = _selectedSubject.ExerciseTypes.Count - 1;
                    }
                    
                    _selectedExerciseType = _selectedSubject.ExerciseTypes[index];
                    if (_exerciseTypesList != null)
                        _exerciseTypesList.SelectedItem = _selectedExerciseType;
                }
                else
                {
                    _selectedExerciseType = null;
                }
                _updatingUI = false;
                
                _hasChanges = true;
            }
        }
        
        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _promptTemplateService.SaveSubjectsAsync(Subjects).Wait();
                _hasChanges = false;
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving changes: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (_hasChanges)
            {
                var result = MessageBox.Show("You have unsaved changes. Are you sure you want to cancel?", 
                    "Unsaved Changes", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    
                if (result == MessageBoxResult.No)
                {
                    return;
                }
            }
            
            DialogResult = false;
        }
    }
} 