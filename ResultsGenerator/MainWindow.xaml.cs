using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ResultsGenerator.Models;
using ResultsGenerator.ViewModels;
using ResultsGenerator.Views;
//using ResultsGenerator.Views;

namespace ResultsGenerator
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private bool _isInDeveloperMode = false;
        
        // User/Developer tabs
        private Border _userTabBorder;
        private Border _developerTabBorder;
        
        // User navigation tabs
        private Border _uploadTabBorder;
        private Border _blueprintTabBorder;
        private Border _resultsTabBorder;
        
        // Developer navigation tabs
        private Border _uploadPromptsTabBorder;
        private Border _promptTemplatesTabBorder;
        private Border _modelParametersTabBorder;
        
        // Navigation grids
        private Grid _navigationGrid;
        private Grid _developerNavigationGrid;
        
        // Content panels - User
        private Grid _uploadContent;
        private Grid _blueprintContent;
        private Grid _resultsContent;
        
        // Content panels - Developer
        private Grid _uploadPromptsContent;
        private Grid _promptTemplatesContent;
        private Grid _modelParametersContent;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
            
            // Subscribe to the navigation event
            _viewModel.NavigateToResultsRequested += ViewModel_NavigateToResultsRequested;
            
            // Initialize UI references after the window is loaded
            Loaded += MainWindow_Loaded;
        }
        
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Find and store references to all UI elements
            
            // User/Developer tabs
            _userTabBorder = FindName("UserTabBorder") as Border;
            _developerTabBorder = FindName("DeveloperTabBorder") as Border;
            
            // Navigation grids
            _navigationGrid = FindName("NavigationGrid") as Grid;
            _developerNavigationGrid = FindName("DeveloperNavigationGrid") as Grid;
            
            // User navigation tabs
            _uploadTabBorder = FindName("UploadTabBorder") as Border;
            _blueprintTabBorder = FindName("BlueprintTabBorder") as Border;
            _resultsTabBorder = FindName("ResultsTabBorder") as Border;
            
            // Developer navigation tabs
            _uploadPromptsTabBorder = FindName("UploadPromptsTabBorder") as Border;
            _promptTemplatesTabBorder = FindName("PromptTemplatesTabBorder") as Border;
            _modelParametersTabBorder = FindName("ModelParametersTabBorder") as Border;
            
            // Content panels - User
            _uploadContent = FindName("UploadContent") as Grid;
            _blueprintContent = FindName("BlueprintContent") as Grid;
            _resultsContent = FindName("ResultsContent") as Grid;
            
            // Content panels - Developer
            _uploadPromptsContent = FindName("UploadPromptsContent") as Grid;
            _promptTemplatesContent = FindName("PromptTemplatesContent") as Grid;
            _modelParametersContent = FindName("ModelParametersContent") as Grid;
        }

        #region User Mode Event Handlers
        private void Border_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    _viewModel.SetImagePath(files[0]);
                }
            }
        }

        private void StudentAnswer_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    // Check if the file is a supported type
                    string extension = Path.GetExtension(files[0]).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp" || extension == ".pdf")
                    {
                        _viewModel.SetImagePath(files[0]);
                    }
                    else
                    {
                        MessageBox.Show("Unsupported file type. Please upload a JPG, PNG, BMP or PDF file.", 
                            "Unsupported File", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private async void AnswerSheet_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    // Check if the file is a supported type
                    string extension = Path.GetExtension(files[0]).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp" || extension == ".pdf")
                    {
                        await _viewModel.SetAnswerSheetPathAsync(files[0]);
                    }
                    else
                    {
                        MessageBox.Show("Unsupported file type. Please upload a JPG, PNG, BMP or PDF file.", 
                            "Unsupported File", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private async void Rubric_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    // Check if the file is a supported type
                    string extension = Path.GetExtension(files[0]).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp" || extension == ".pdf")
                    {
                        await _viewModel.SetRubricPathAsync(files[0]);
                    }
                    else
                    {
                        MessageBox.Show("Unsupported file type. Please upload a JPG, PNG, BMP or PDF file.", 
                            "Unsupported File", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void Border_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                
                if (files != null && files.Length > 0)
                {
                    // Check if the file is a supported type
                    string extension = Path.GetExtension(files[0]).ToLower();
                    if (extension == ".jpg" || extension == ".jpeg" || extension == ".png" || extension == ".bmp" || extension == ".pdf")
                    {
                        e.Effects = DragDropEffects.Copy;
                    }
                    else
                    {
                        e.Effects = DragDropEffects.None;
                    }
                }
                else
                {
                    e.Effects = DragDropEffects.None;
                }
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_viewModel.SelectedStudent != null)
            {
                var detailsWindow = new StudentDetailsWindow(_viewModel.SelectedStudent);
                detailsWindow.Owner = this;
                detailsWindow.ShowDialog();
            }
        }
        #endregion

        #region User/Developer Mode Switching
        private void User_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            if (_isInDeveloperMode)
            {
                SwitchToUserMode();
            }
        }
        
        private void Developer_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            if (!_isInDeveloperMode)
            {
                SwitchToDeveloperMode();
            }
        }
        
        private void SwitchToUserMode()
        {
            // Update tab styling
            if (_userTabBorder != null)
            {
                _userTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                TextBlock userText = _userTabBorder.Child as TextBlock;
                if (userText != null)
                {
                    userText.Foreground = new SolidColorBrush(Colors.White);
                }
            }
            
            if (_developerTabBorder != null)
            {
                _developerTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#78C77E"));
                TextBlock devText = _developerTabBorder.Child as TextBlock;
                if (devText != null)
                {
                    devText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"));
                }
            }
            
            // Show user navigation and hide developer navigation
            if (_navigationGrid != null) _navigationGrid.Visibility = Visibility.Visible;
            if (_developerNavigationGrid != null) _developerNavigationGrid.Visibility = Visibility.Collapsed;
            
            // Hide all developer content
            if (_uploadPromptsContent != null) _uploadPromptsContent.Visibility = Visibility.Collapsed;
            if (_promptTemplatesContent != null) _promptTemplatesContent.Visibility = Visibility.Collapsed;
            if (_modelParametersContent != null) _modelParametersContent.Visibility = Visibility.Collapsed;
            
            // Show the appropriate user content based on the previously selected tab
            if (_uploadTabBorder != null && _uploadTabBorder.BorderThickness.Bottom > 0)
            {
                if (_uploadContent != null) _uploadContent.Visibility = Visibility.Visible;
            }
            else if (_blueprintTabBorder != null && _blueprintTabBorder.BorderThickness.Bottom > 0)
            {
                if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Visible;
            }
            else if (_resultsTabBorder != null && _resultsTabBorder.BorderThickness.Bottom > 0)
            {
                if (_resultsContent != null) _resultsContent.Visibility = Visibility.Visible;
            }
            else
            {
                // Default to Upload tab
                if (_uploadContent != null) _uploadContent.Visibility = Visibility.Visible;
                if (_uploadTabBorder != null)
                {
                    _uploadTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                    _uploadTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                    _uploadTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
                }
            }
            
            _isInDeveloperMode = false;
        }
        
        private void SwitchToDeveloperMode()
        {
            // Update tab styling
            if (_userTabBorder != null)
            {
                _userTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#78C77E"));
                TextBlock userText = _userTabBorder.Child as TextBlock;
                if (userText != null)
                {
                    userText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"));
                }
            }
            
            if (_developerTabBorder != null)
            {
                _developerTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                TextBlock devText = _developerTabBorder.Child as TextBlock;
                if (devText != null)
                {
                    devText.Foreground = new SolidColorBrush(Colors.White);
                }
            }
            
            // Hide user navigation and show developer navigation
            if (_navigationGrid != null) _navigationGrid.Visibility = Visibility.Collapsed;
            if (_developerNavigationGrid != null) _developerNavigationGrid.Visibility = Visibility.Visible;
            
            // Hide all user content
            if (_uploadContent != null) _uploadContent.Visibility = Visibility.Collapsed;
            if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Collapsed;
            if (_resultsContent != null) _resultsContent.Visibility = Visibility.Collapsed;
            
            // Show Upload Prompts content by default
            if (_uploadPromptsContent != null) _uploadPromptsContent.Visibility = Visibility.Visible;
            if (_promptTemplatesContent != null) _promptTemplatesContent.Visibility = Visibility.Collapsed;
            if (_modelParametersContent != null) _modelParametersContent.Visibility = Visibility.Collapsed;
            
            _isInDeveloperMode = true;
        }
        #endregion

        #region User Navigation Tabs
        private void Upload_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Upload content, hide others
            if (_uploadContent != null) _uploadContent.Visibility = Visibility.Visible;
            if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Collapsed;
            if (_resultsContent != null) _resultsContent.Visibility = Visibility.Collapsed;
            
            // Update tab styling
            if (_uploadTabBorder != null)
            {
                _uploadTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                _uploadTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _uploadTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
            
            if (_blueprintTabBorder != null)
            {
                _blueprintTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _blueprintTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_resultsTabBorder != null)
            {
                _resultsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _resultsTabBorder.BorderThickness = new Thickness(0);
            }
        }
        
        private void Blueprint_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Blueprint content, hide others
            if (_uploadContent != null) _uploadContent.Visibility = Visibility.Collapsed;
            if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Visible;
            if (_resultsContent != null) _resultsContent.Visibility = Visibility.Collapsed;
            
            // Update tab styling
            if (_uploadTabBorder != null)
            {
                _uploadTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _uploadTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_blueprintTabBorder != null)
            {
                _blueprintTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                _blueprintTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _blueprintTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
            
            if (_resultsTabBorder != null)
            {
                _resultsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _resultsTabBorder.BorderThickness = new Thickness(0);
            }
        }
        
        private void Results_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Results content, hide others
            if (_uploadContent != null) _uploadContent.Visibility = Visibility.Collapsed;
            if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Collapsed;
            if (_resultsContent != null) _resultsContent.Visibility = Visibility.Visible;
            
            // Update tab styling
            if (_uploadTabBorder != null)
            {
                _uploadTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _uploadTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_blueprintTabBorder != null)
            {
                _blueprintTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _blueprintTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_resultsTabBorder != null)
            {
                _resultsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                _resultsTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _resultsTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
        }
        #endregion

        #region Developer Navigation Tabs
        private void UploadPrompts_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Upload Prompts content, hide others
            if (_uploadPromptsContent != null) _uploadPromptsContent.Visibility = Visibility.Visible;
            if (_promptTemplatesContent != null) _promptTemplatesContent.Visibility = Visibility.Collapsed;
            if (_modelParametersContent != null) _modelParametersContent.Visibility = Visibility.Collapsed;
            
            // Update tab styling
            if (_uploadPromptsTabBorder != null)
            {
                _uploadPromptsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                _uploadPromptsTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _uploadPromptsTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
            
            if (_promptTemplatesTabBorder != null)
            {
                _promptTemplatesTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
                _promptTemplatesTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_modelParametersTabBorder != null)
            {
                _modelParametersTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
                _modelParametersTabBorder.BorderThickness = new Thickness(0);
            }
        }
        
        private void PromptTemplates_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Prompt Templates content, hide others
            if (_uploadPromptsContent != null) _uploadPromptsContent.Visibility = Visibility.Collapsed;
            if (_promptTemplatesContent != null) _promptTemplatesContent.Visibility = Visibility.Visible;
            if (_modelParametersContent != null) _modelParametersContent.Visibility = Visibility.Collapsed;
            
            // Update tab styling
            if (_uploadPromptsTabBorder != null)
            {
                _uploadPromptsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
                _uploadPromptsTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_promptTemplatesTabBorder != null)
            {
                _promptTemplatesTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                _promptTemplatesTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _promptTemplatesTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
            
        }
        
        private void ModelParameters_Tab_Click(object sender, MouseButtonEventArgs e)
        {
            // Show Model Parameters content, hide others
            if (_uploadPromptsContent != null) _uploadPromptsContent.Visibility = Visibility.Collapsed;
            if (_promptTemplatesContent != null) _promptTemplatesContent.Visibility = Visibility.Collapsed;
            if (_modelParametersContent != null) _modelParametersContent.Visibility = Visibility.Visible;
            
            // Update tab styling
            if (_uploadPromptsTabBorder != null)
            {
                _uploadPromptsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
                _uploadPromptsTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_promptTemplatesTabBorder != null)
            {
                _promptTemplatesTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8BC34A"));
                _promptTemplatesTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_modelParametersTabBorder != null)
            {
                _modelParametersTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                _modelParametersTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _modelParametersTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
        }
        #endregion

        private void ViewModel_NavigateToResultsRequested(object sender, EventArgs e)
        {
            // Navigate to Results tab
            if (_uploadContent != null) _uploadContent.Visibility = Visibility.Collapsed;
            if (_blueprintContent != null) _blueprintContent.Visibility = Visibility.Collapsed;
            if (_resultsContent != null) _resultsContent.Visibility = Visibility.Visible;
            
            // Update tab styling
            if (_uploadTabBorder != null)
            {
                _uploadTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _uploadTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_blueprintTabBorder != null)
            {
                _blueprintTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#64B5F6"));
                _blueprintTabBorder.BorderThickness = new Thickness(0);
            }
            
            if (_resultsTabBorder != null)
            {
                _resultsTabBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                _resultsTabBorder.BorderThickness = new Thickness(0, 0, 0, 3);
                _resultsTabBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFC107"));
            }
        }
    }
}
