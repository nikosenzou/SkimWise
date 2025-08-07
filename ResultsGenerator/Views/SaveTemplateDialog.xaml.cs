using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ResultsGenerator.Views
{
    public partial class SaveTemplateDialog : Window
    {
        public string EnteredTemplateName { get; private set; }
        public bool IsSaved { get; private set; }

        public SaveTemplateDialog()
        {
            InitializeComponent();
            IsSaved = false;
            TemplateName.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TemplateName.Text))
            {
                MessageBox.Show("Please enter a template name.", "Name Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                TemplateName.Focus();
                return;
            }

            EnteredTemplateName = TemplateName.Text;
            IsSaved = true;
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
} 