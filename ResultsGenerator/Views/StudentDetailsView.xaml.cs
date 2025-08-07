using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ResultsGenerator.Helpers;
using ResultsGenerator.Models;

namespace ResultsGenerator.Views
{
    public partial class StudentDetailsView : UserControl
    {
        public Student Student
        {
            get { return (Student)GetValue(StudentProperty); }
            set { SetValue(StudentProperty, value); }
        }

        public static readonly DependencyProperty StudentProperty =
            DependencyProperty.Register("Student", typeof(Student), typeof(StudentDetailsView), 
                new PropertyMetadata(null, OnStudentChanged));

        private static void OnStudentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is StudentDetailsView view && e.NewValue is Student student)
            {
                view.DataContext = student;
                view.UpdateAnswerSheetImage(student.AnswerSheetImage);
            }
        }

        public StudentDetailsView()
        {
            InitializeComponent();
        } 

        private void UpdateAnswerSheetImage(byte[] imageData)
        {
            if (imageData != null && imageData.Length > 0)
            {
                try
                {
                    AnswerSheetImage.Source = ImageHelper.ByteArrayToImage(imageData);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // If this view is inside a popup or dialog, close it
            var window = Window.GetWindow(this);
            if (window != null && window.Name == "StudentDetailsWindow")
            {
                window.Close();
            }
        }
    }
}