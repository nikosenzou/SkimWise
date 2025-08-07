using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using ResultsGenerator.Helpers;
using ResultsGenerator.Models;

namespace ResultsGenerator.Views
{
    public partial class StudentDetailsWindow : Window
    {
        public Student Student { get; private set; }

        public StudentDetailsWindow(Student student)
        {
            InitializeComponent();
            Student = student ?? throw new ArgumentNullException(nameof(student));
            DataContext = Student;
            
            // Load image
            LoadStudentImage();
        }

        private void LoadStudentImage()
        {
            /*if (Student.AnswerSheetImage != null && Student.AnswerSheetImage.Length > 0)
            {
                try
                {
                    // Use helper to convert byte array to image
                    AnswerSheetImage.Source = ImageHelper.ByteArrayToImage(Student.AnswerSheetImage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }*/
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}