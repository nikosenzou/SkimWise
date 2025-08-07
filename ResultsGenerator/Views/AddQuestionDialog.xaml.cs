using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using ResultsGenerator.Models;

namespace ResultsGenerator.Views
{
    public partial class AddQuestionDialog : Window
    {
        private ObservableCollection<Subject> _subjects;
        
        public BlueprintQuestion Question { get; private set; }
        
        public AddQuestionDialog(ObservableCollection<Subject> subjects)
        {
            InitializeComponent();
            
            _subjects = subjects;
            SubjectComboBox.ItemsSource = _subjects;
            
            if (_subjects.Count > 0)
            {
                SubjectComboBox.SelectedIndex = 0;
            }
        }
        
        private void SubjectComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedSubject = SubjectComboBox.SelectedItem as Subject;
            if (selectedSubject != null)
            {
                ExerciseTypeComboBox.ItemsSource = selectedSubject.ExerciseTypes;
                if (selectedSubject.ExerciseTypes.Count > 0)
                {
                    ExerciseTypeComboBox.SelectedIndex = 0;
                }
            }
        }
        
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (!int.TryParse(QuestionNumberTextBox.Text, out int questionNumber))
            {
                MessageBox.Show("Please enter a valid question number.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (!int.TryParse(MarksTextBox.Text, out int marks))
            {
                MessageBox.Show("Please enter a valid marks value.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var selectedSubject = SubjectComboBox.SelectedItem as Subject;
            if (selectedSubject == null)
            {
                MessageBox.Show("Please select a subject.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var selectedExerciseType = ExerciseTypeComboBox.SelectedItem as ExerciseType;
            if (selectedExerciseType == null)
            {
                MessageBox.Show("Please select an exercise type.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Create the question
            Question = new BlueprintQuestion
            {
                QuestionNumber = questionNumber,
                Marks = marks,
                SubjectId = selectedSubject.Id,
                SubjectName = selectedSubject.Name,
                ExerciseTypeId = selectedExerciseType.Id,
                ExerciseTypeName = selectedExerciseType.Name,
                PromptText = selectedExerciseType.PromptText
            };
            
            DialogResult = true;
            Close();
        }
        
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
} 