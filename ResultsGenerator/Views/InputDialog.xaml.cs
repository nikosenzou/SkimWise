using System.Windows;

namespace ResultsGenerator.Views
{
    public partial class InputDialog : Window
    {
        public string InputText { get; private set; }
        
        public InputDialog(string title, string prompt, string defaultValue = "")
        {
            InitializeComponent();
            
            // Set window properties
            Title = title;
            TitleTextBlock.Text = title;
            PromptTextBlock.Text = prompt;
            InputTextBox.Text = defaultValue;
            
            // Focus the text box
            InputTextBox.Focus();
        }
        
        private void OK_Click(object sender, RoutedEventArgs e)
        {
            InputText = InputTextBox.Text;
            DialogResult = true;
            Close();
        }
        
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
} 