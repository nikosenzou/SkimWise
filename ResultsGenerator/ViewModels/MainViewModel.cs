using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using ResultsGenerator.Models;
using System.ComponentModel;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using OpenAI;
using OpenAI.Chat;
using System.Windows.Data;
using System.Windows.Controls;
using ResultsGenerator.Services;
using ResultsGenerator.Views;
using Azure.Core;
using System.Threading;

namespace ResultsGenerator.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IGoogleVisionService _googleVisionService;
        private readonly PromptTemplateService _promptTemplateService;
        private readonly PdfProcessingService _pdfProcessingService;
        private CancellationTokenSource _cancellationTokenSource;
        private ModelParameters _modelParameters;

        // Event for requesting navigation to Results tab
        public event EventHandler NavigateToResultsRequested;

        // Properties for binding
        private ObservableCollection<Student> _students;
        private bool _isProcessing;
        private Student _selectedStudent;
        private string _searchQuery;
        private ObservableCollection<Student> _filteredStudents;
        private ObservableCollection<UploadedFile> _uploadedFiles;
        private bool _isGpt4oSelected = true;
        private bool _isGpt4oMiniSelected;
        private string _currentStudentName;
        private UploadedFile _answerSheetFile;
        private UploadedFile _rubricFile;
        private ObservableCollection<UploadedFile> _answerSheetFiles;
        private ObservableCollection<UploadedFile> _rubricFiles;
        private bool _useDirectImageProcessing = true;
        private bool _useGoogleVisionExtraction;
        private string _extractedText;
        private string _googleCredentialsPath;
        private bool _showPredefinedInstructions = false;
        private string _predefinedInstructions;
        private string _studentAnswersPrompt;
        private string _answerSheetPrompt;
        private string _rubricPrompt;
        private bool _hasAnswerSheet;
        private bool _hasRubric;
        
        // Blueprint properties
        private ObservableCollection<BlueprintQuestion> _blueprintQuestions;
        private BlueprintQuestion _selectedBlueprintQuestion;
        
        // Prompt Templates properties
        private ObservableCollection<Subject> _subjects;
        private Subject _selectedSubject;
        private ExerciseType _selectedExerciseType;
        private string _currentPromptText;

        // Properties
        public ObservableCollection<Student> Students
        {
            get => _students;
            set => SetProperty(ref _students, value);
        }

        public ObservableCollection<Student> FilteredStudents
        {
            get => _filteredStudents;
            set => SetProperty(ref _filteredStudents, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set => SetProperty(ref _isProcessing, value);
        }

        public Student SelectedStudent
        {
            get => _selectedStudent;
            set => SetProperty(ref _selectedStudent, value);
        }

        public ObservableCollection<UploadedFile> UploadedFiles
        {
            get => _uploadedFiles;
            set => SetProperty(ref _uploadedFiles, value);
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                SetProperty(ref _searchQuery, value);
                FilterStudents();
            }
        }

        public bool IsGpt4oSelected
        {
            get => _isGpt4oSelected;
            set
            {
                if (SetProperty(ref _isGpt4oSelected, value) && value)
                {
                    IsGpt4oMiniSelected = false;
                }
            }
        }

        public bool IsGpt4oMiniSelected
        {
            get => _isGpt4oMiniSelected;
            set
            {
                if (SetProperty(ref _isGpt4oMiniSelected, value) && value)
                {
                    IsGpt4oSelected = false;
                }
            }
        }

        public string CurrentStudentName
        {
            get => _currentStudentName;
            set => SetProperty(ref _currentStudentName, value);
        }

        public UploadedFile AnswerSheetFile
        {
            get => _answerSheetFile;
            set => SetProperty(ref _answerSheetFile, value);
        }

        public UploadedFile RubricFile
        {
            get => _rubricFile;
            set => SetProperty(ref _rubricFile, value);
        }

        public ObservableCollection<UploadedFile> AnswerSheetFiles
        {
            get => _answerSheetFiles;
            set => SetProperty(ref _answerSheetFiles, value);
        }

        public ObservableCollection<UploadedFile> RubricFiles
        {
            get => _rubricFiles;
            set => SetProperty(ref _rubricFiles, value);
        }

        public bool UseDirectImageProcessing
        {
            get => _useDirectImageProcessing;
            set
            {
                if (SetProperty(ref _useDirectImageProcessing, value) && value)
                {
                    UseGoogleVisionExtraction = false;
                }
            }
        }

        public bool UseGoogleVisionExtraction
        {
            get => _useGoogleVisionExtraction;
            set
            {
                if (SetProperty(ref _useGoogleVisionExtraction, value) && value)
                {
                    UseDirectImageProcessing = false;
                }
            }
        }

        public string ExtractedText
        {
            get => _extractedText;
            set => SetProperty(ref _extractedText, value);
        }

        public string GoogleCredentialsPath
        {
            get => _googleCredentialsPath;
            set => SetProperty(ref _googleCredentialsPath, value);
        }

        public bool ShowPredefinedInstructions
        {
            get => _showPredefinedInstructions;
            set => SetProperty(ref _showPredefinedInstructions, value);
        }

        public string PredefinedInstructions
        {
            get => _predefinedInstructions;
            set => SetProperty(ref _predefinedInstructions, value);
        }

        public string StudentAnswersPrompt
        {
            get => _studentAnswersPrompt;
            set => SetProperty(ref _studentAnswersPrompt, value);
        }

        public string AnswerSheetPrompt
        {
            get => _answerSheetPrompt;
            set => SetProperty(ref _answerSheetPrompt, value);
        }

        public string RubricPrompt
        {
            get => _rubricPrompt;
            set => SetProperty(ref _rubricPrompt, value);
        }

        public bool HasAnswerSheet
        {
            get => _hasAnswerSheet;
            set => SetProperty(ref _hasAnswerSheet, value);
        }

        public bool HasRubric
        {
            get => _hasRubric;
            set => SetProperty(ref _hasRubric, value);
        }

        // Blueprint properties
        public ObservableCollection<BlueprintQuestion> BlueprintQuestions
        {
            get => _blueprintQuestions;
            set => SetProperty(ref _blueprintQuestions, value);
        }

        public BlueprintQuestion SelectedBlueprintQuestion
        {
            get => _selectedBlueprintQuestion;
            set => SetProperty(ref _selectedBlueprintQuestion, value);
        }
        
        // Model Parameters property
        public ModelParameters ModelParameters
        {
            get => _modelParameters;
            set => SetProperty(ref _modelParameters, value);
        }
        
        // Subject properties
        public ObservableCollection<Subject> Subjects
        {
            get => _subjects;
            set => SetProperty(ref _subjects, value);
        }
        
        public Subject SelectedSubject
        {
            get => _selectedSubject;
            set
            {
                if (SetProperty(ref _selectedSubject, value) && value != null)
                {
                    // When subject changes, reset exercise type and prompt text
                    SelectedExerciseType = value.ExerciseTypes.FirstOrDefault();
                }
            }
        }
        
        public ExerciseType SelectedExerciseType
        {
            get => _selectedExerciseType;
            set
            {
                if (SetProperty(ref _selectedExerciseType, value) && value != null)
                {
                    // When exercise type changes, update the prompt text
                    CurrentPromptText = value.PromptText ?? string.Empty;
                }
            }
        }
        
        public string CurrentPromptText
        {
            get => _currentPromptText;
            set => SetProperty(ref _currentPromptText, value);
        }

        // Commands
        public ICommand UploadImagesCommand { get; private set; }
        public ICommand CalculateResultsCommand { get; private set; }
        public ICommand RemoveFileCommand { get; private set; }
        public ICommand UploadAnswerSheetCommand { get; private set; }
        public ICommand UploadRubricCommand { get; private set; }
        public ICommand ConfigureGoogleCredentialsCommand { get; private set; }
        public ICommand RemoveAnswerSheetCommand { get; private set; }
        public ICommand RemoveRubricCommand { get; private set; }
        public ICommand StopProcessingCommand { get; private set; }
        
        // Blueprint commands
        public ICommand AddQuestionCommand { get; private set; }
        public ICommand RemoveQuestionCommand { get; private set; }
        
        // Model Parameters commands
        public ICommand SaveModelParametersCommand { get; private set; }
        
        // Prompt Templates commands
        public ICommand SavePromptCommand { get; private set; }
        public ICommand ManageSubjectsCommand { get; private set; }

        public MainViewModel()
        {
            _googleVisionService = new GoogleVisionService();
            _promptTemplateService = new PromptTemplateService();
            _pdfProcessingService = new PdfProcessingService();
            
            _students = new ObservableCollection<Student>();
            _filteredStudents = new ObservableCollection<Student>();
            _uploadedFiles = new ObservableCollection<UploadedFile>();
            _answerSheetFiles = new ObservableCollection<UploadedFile>();
            _rubricFiles = new ObservableCollection<UploadedFile>();
            _subjects = new ObservableCollection<Subject>();
            _blueprintQuestions = new ObservableCollection<BlueprintQuestion>();
            _modelParameters = new ModelParameters(); // Initialize with default values
            
            // Initialize new properties
            _predefinedInstructions = "Check this student paper accurately and provide feedback.\n\nJSON response should be like this:\n{\nStudentName: \"if present\",\nFeedback: \"\",\nMarks: \"obtained/total\"\n}";
            _studentAnswersPrompt = "";
            _answerSheetPrompt = "";
            _rubricPrompt = "";
            _hasAnswerSheet = false;
            _hasRubric = false;
            _currentPromptText = "";
            
            // Initialize commands
            UploadImagesCommand = new RelayCommand(UploadImages);
            CalculateResultsCommand = new RelayCommand(CalculateResults);
            RemoveFileCommand = new RelayCommand<UploadedFile>(RemoveFile);
            UploadAnswerSheetCommand = new RelayCommand(UploadAnswerSheet);
            UploadRubricCommand = new RelayCommand(UploadRubric);
            ConfigureGoogleCredentialsCommand = new RelayCommand(ConfigureGoogleCredentials);
            RemoveAnswerSheetCommand = new RelayCommand<UploadedFile>(RemoveAnswerSheet);
            RemoveRubricCommand = new RelayCommand<UploadedFile>(RemoveRubric);
            StopProcessingCommand = new RelayCommand(StopProcessing);
            
            // Blueprint commands
            AddQuestionCommand = new RelayCommand(AddQuestion);
            RemoveQuestionCommand = new RelayCommand<BlueprintQuestion>(RemoveQuestion);
            
            // Model Parameters commands
            SaveModelParametersCommand = new RelayCommand(SaveModelParameters);
            
            // Prompt Templates commands
            SavePromptCommand = new RelayCommand(SavePrompt, CanSavePrompt);
            ManageSubjectsCommand = new RelayCommand(ManageSubjects);
            
            // Load subjects and model parameters
            _ = LoadSubjectsAsync();
            _ = LoadModelParametersAsync();
        }
        
        private void RemoveFile(UploadedFile file)
        {
            if (file != null)
            {
                UploadedFiles.Remove(file);
            }
        }
        
        private void RemoveAnswerSheet(UploadedFile file)
        {
            if (file != null && AnswerSheetFiles.Contains(file))
            {
                AnswerSheetFiles.Remove(file);
                AnswerSheetFile = null;
                HasAnswerSheet = false;
            }
        }
        
        private void RemoveRubric(UploadedFile file)
        {
            if (file != null && RubricFiles.Contains(file))
            {
                RubricFiles.Remove(file);
                RubricFile = null;
                HasRubric = false;
            }
        }
        
        // Blueprint methods
        private void AddQuestion()
        {
            var dialog = new AddQuestionDialog(Subjects);
            dialog.Owner = Application.Current.MainWindow;
            
            if (dialog.ShowDialog() == true)
            {
                BlueprintQuestions.Add(dialog.Question);
            }
        }
        
        private void RemoveQuestion(BlueprintQuestion question)
        {
            if (question != null)
            {
                BlueprintQuestions.Remove(question);
            }
        }
        
        private async void UploadImages()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    foreach (var filePath in openFileDialog.FileNames)
                    {
                        string extension = Path.GetExtension(filePath).ToLower();
                        
                        if (extension == ".pdf")
                        {
                            // Process PDF file
                            var pdfFiles = await _pdfProcessingService.ProcessPdfFileAsync(filePath, FileType.StudentAnswer);
                            
                            // Set page numbers and total pages
                            int totalPages = pdfFiles.Count;
                            for (int i = 0; i < totalPages; i++)
                            {
                                pdfFiles[i].PageNumber = i + 1;
                                pdfFiles[i].TotalPages = totalPages;
                            }
                            
                            // Add all pages to the collection
                            foreach (var file in pdfFiles)
                            {
                                UploadedFiles.Add(file);
                            }
                        }
                        else
                        {
                            // Process regular image file
                            var uploadedFile = new UploadedFile(filePath, FileType.StudentAnswer);
                            UploadedFiles.Add(uploadedFile);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading file: {ex.Message}");
                }
            }
        }

        private async void UploadAnswerSheet()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                await SetAnswerSheetPathAsync(filePath);
                HasAnswerSheet = true;
            }
        }
        
        private async void UploadRubric()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                await SetRubricPathAsync(filePath);
                HasRubric = true;
            }
        }

        private void ConfigureGoogleCredentials()
        {
            var dialog = new ConfigureGoogleCredentialsDialog(GoogleCredentialsPath);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    GoogleCredentialsPath = dialog.SelectedCredentialsPath;
                    _googleVisionService.ConfigureCredentials(GoogleCredentialsPath);
                    
                    MessageBox.Show("Google Vision API credentials configured successfully.", 
                        "Configuration Successful", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error configuring Google Vision API credentials: {ex.Message}", 
                        "Configuration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void StopProcessing()
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                _cancellationTokenSource.Cancel();
                MessageBox.Show("Processing has been stopped.", "Processing Stopped", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void CalculateResults()
        {
            if (UploadedFiles.Count == 0)
            {
                MessageBox.Show("Please select at least one student answer image first.");
                return;
            }

            if (UseGoogleVisionExtraction && string.IsNullOrEmpty(GoogleCredentialsPath))
            {
                MessageBox.Show("Google Vision API credentials are not configured. Please configure them first.",
                    "Credentials Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                ConfigureGoogleCredentials();
                return;
            }

            // Create a new cancellation token source
            _cancellationTokenSource = new CancellationTokenSource();

            IsProcessing = true;

            try
            {
                // Trigger navigation to Results tab
                NavigateToResultsRequested?.Invoke(this, EventArgs.Empty);

                // Process each uploaded student answer file
                foreach (var uploadedFile in UploadedFiles)
                {
                    // Check for cancellation
                    if (_cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        break;
                    }

                    var endpoint = new Uri("https://api.openai.com/v1/");
                    var credential = new System.ClientModel.ApiKeyCredential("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");

                    // Select model based on radio button selection
                    var model = IsGpt4oSelected ? "gpt-4o" : "gpt-4o-mini";

                    var openAIOptions = new OpenAIClientOptions()
                    {
                        Endpoint = endpoint
                    };

                    var client = new ChatClient(model, credential, openAIOptions);

                    var requestOptions = new ChatCompletionOptions()
                    {
                        Temperature = ModelParameters.Temperature,
                        TopP = ModelParameters.TopP,
                        MaxOutputTokenCount = ModelParameters.MaxOutputTokens,
                        ResponseFormat = ModelParameters.ResponseFormat == "json_object" ?
                            ChatResponseFormat.CreateJsonObjectFormat() : null
                    };

                    string extractedText = string.Empty;

                    // Extract text using Google Vision API if selected
                    if (UseGoogleVisionExtraction)
                    {
                        extractedText = await _googleVisionService.ExtractTextFromImageAsync(uploadedFile.FileData);
                        ExtractedText = extractedText;
                    }

                    // Prepare Chat Request
                    List<ChatMessage> userContent = new List<ChatMessage>();

                    // Use the predefined instructions from the developer tab
                    string instructions = !string.IsNullOrWhiteSpace(PredefinedInstructions)
                        ? PredefinedInstructions
                        : "Check this student paper accurately and provide feedback.\n\nJSON response should be like this:\n{\nStudentName: \"if present\",\nFeedback: \"\",\nMarks: \"obtained/total\"\n}";

                    // Add blueprint prompts if available
                    if (BlueprintQuestions.Count > 0)
                    {
                        instructions += "\n\nThis paper has the following questions:\n";

                        foreach (var question in BlueprintQuestions)
                        {
                            instructions += $"\nQuestion {question.QuestionNumber}: {question.Marks} marks - {question.ExerciseTypeName}\n";

                            // Add the prompt text for this question type if available
                            if (!string.IsNullOrWhiteSpace(question.PromptText))
                            {
                                instructions += $"Instructions for {question.ExerciseTypeName}: {question.PromptText}\n";
                            }
                            // Special case for Free Writing
                            else if (question.ExerciseTypeName.Contains("Free Writing") || question.ExerciseTypeName.Contains("Writing"))
                            {
                                if (HasRubric)
                                {
                                    instructions += "Use the provided rubric for evaluating the free writing section.\n";
                                }
                                else
                                {
                                    instructions += "For free writing, evaluate clarity, coherence, grammar, vocabulary usage, and overall effectiveness of communication.\n";
                                }
                            }
                        }
                    }

                    // System message with predefined instructions
                    userContent.Add(new SystemChatMessage(instructions));

                    // User message with image or extracted text
                    string studentAnswersText = "Check this student answer sheet";
                    if (!string.IsNullOrWhiteSpace(StudentAnswersPrompt))
                    {
                        studentAnswersText = StudentAnswersPrompt;
                    }

                    // Add PDF page information if applicable
                    if (uploadedFile.IsFromPdf)
                    {
                        studentAnswersText += $" (Page {uploadedFile.PageNumber} of {uploadedFile.TotalPages})";
                    }

                    if (UseDirectImageProcessing)
                    {
                        userContent.Add(new UserChatMessage(
                            ChatMessageContentPart.CreateTextPart(studentAnswersText),
                            ChatMessageContentPart.CreateImagePart(
                                BinaryData.FromBytes(uploadedFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                            )
                        ));
                    }
                    else if (UseGoogleVisionExtraction)
                    {
                        userContent.Add(new UserChatMessage(
                            ChatMessageContentPart.CreateTextPart($"{studentAnswersText} with extracted text:\n\n{extractedText}")
                        ));
                    }

                    // Add answer sheet if available
                    if (AnswerSheetFiles.Count > 0)
                    {
                        string answerSheetText = "Here is the answer sheet for reference";
                        if (!string.IsNullOrWhiteSpace(AnswerSheetPrompt))
                        {
                            answerSheetText = AnswerSheetPrompt;
                        }

                        foreach (var answerSheetFile in AnswerSheetFiles)
                        {
                            // Add PDF page information if applicable
                            if (answerSheetFile.IsFromPdf)
                            {
                                answerSheetText += $" (Page {answerSheetFile.PageNumber} of {answerSheetFile.TotalPages})";
                            }

                            userContent.Add(new UserChatMessage(
                                ChatMessageContentPart.CreateTextPart(answerSheetText),
                                ChatMessageContentPart.CreateImagePart(
                                    BinaryData.FromBytes(answerSheetFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                                )
                            ));
                        }
                    }

                    // Add rubric if available
                    if (RubricFiles.Count > 0)
                    {
                        string rubricText = "Here is the rubric for reference";
                        if (!string.IsNullOrWhiteSpace(RubricPrompt))
                        {
                            rubricText = RubricPrompt;
                        }

                        foreach (var rubricFile in RubricFiles)
                        {
                            // Add PDF page information if applicable
                            if (rubricFile.IsFromPdf)
                            {
                                rubricText += $" (Page {rubricFile.PageNumber} of {rubricFile.TotalPages})";
                            }

                            userContent.Add(new UserChatMessage(
                                ChatMessageContentPart.CreateTextPart(rubricText),
                                ChatMessageContentPart.CreateImagePart(
                                    BinaryData.FromBytes(rubricFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                                )
                            ));
                        }
                    }

                    // Send Request with cancellation token
                    var response = await client.CompleteChatAsync(userContent, requestOptions, _cancellationTokenSource.Token);

                    // Get JSON Response
                    string jsonResponse = response.Value.Content[0].Text;

                    // Parse JSON
                    var parsedResponse = JsonSerializer.Deserialize<StudentEvaluation>(jsonResponse);

                    // Create student and add to collection
                    var newStudent = new Student
                    {
                        StudentName = !string.IsNullOrWhiteSpace(CurrentStudentName) ? CurrentStudentName : parsedResponse.StudentName,
                        Feedback = parsedResponse.Feedback,
                        Marks = parsedResponse.Marks,
                        /*ImageData = uploadedFile.FileData,
                        ImageFileName = uploadedFile.FileName,
                        Date = DateTime.Now,
                        AnalysisJson = jsonResponse*/
                    };

                    Students.Add(newStudent);
                    FilterStudents();

                    // Clear the student name for next entry
                    CurrentStudentName = string.Empty;

                    // Select the newly added student
                    SelectedStudent = newStudent;
                }

                // Clean up temporary PDF files after processing
                CleanupTempFiles();
            }
            catch (OperationCanceledException)
            {
                // Operation was canceled by the user
                MessageBox.Show("Processing was canceled.", "Canceled", MessageBoxButton.OK, MessageBoxImage.Information);

                // Clean up temporary PDF files
                CleanupTempFiles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating results: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                // Clean up temporary PDF files
                CleanupTempFiles();
            }
            finally
            {
                IsProcessing = false;
                _cancellationTokenSource = null;
            }
        }

        /* private async void CalculateResults()
         {
             if (UploadedFiles.Count == 0)
             {
                 MessageBox.Show("Please select at least one student answer image first.");
                 return;
             }

             if (UseGoogleVisionExtraction && string.IsNullOrEmpty(GoogleCredentialsPath))
             {
                 MessageBox.Show("Google Vision API credentials are not configured. Please configure them first.", 
                     "Credentials Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                 ConfigureGoogleCredentials();
                 return;
             }

             // Create a new cancellation token source
             _cancellationTokenSource = new CancellationTokenSource();

             IsProcessing = true;

             try
             {
                 // Trigger navigation to Results tab
                 NavigateToResultsRequested?.Invoke(this, EventArgs.Empty);

                 // Process each uploaded student answer file
                 foreach (var uploadedFile in UploadedFiles)
                 {
                     // Check for cancellation
                     if (_cancellationTokenSource.Token.IsCancellationRequested)
                     {
                         break;
                     }

                     var endpoint = new Uri("https://models.inference.ai.azure.com");
                     var credential = new System.ClientModel.ApiKeyCredential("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");

                     // Select model based on radio button selection
                     var model = IsGpt4oSelected ? "gpt-4o" : "gpt-4o-mini";

                     var openAIOptions = new OpenAIClientOptions()
                     {
                         Endpoint = endpoint
                     };

                     var client = new ChatClient(model, credential, openAIOptions);

                     var requestOptions = new ChatCompletionOptions()
                     {
                         Temperature = ModelParameters.Temperature,
                         TopP = ModelParameters.TopP,
                         MaxOutputTokenCount = ModelParameters.MaxOutputTokens,
                         ResponseFormat = ModelParameters.ResponseFormat == "json_object" ? 
                             ChatResponseFormat.CreateJsonObjectFormat() : null
                     };

                     string extractedText = string.Empty;

                     // Extract text using Google Vision API if selected
                     if (UseGoogleVisionExtraction)
                     {
                         extractedText = await _googleVisionService.ExtractTextFromImageAsync(uploadedFile.FileData);
                         ExtractedText = extractedText;
                     }

                     // Prepare Chat Request
                     List<ChatMessage> userContent = new List<ChatMessage>();

                     // Use the predefined instructions from the developer tab
                     string instructions = !string.IsNullOrWhiteSpace(PredefinedInstructions) 
                         ? PredefinedInstructions 
                         : "Check this student paper accurately and provide feedback.\n\nJSON response should be like this:\n{\nStudentName: \"if present\",\nFeedback: \"\",\nMarks: \"obtained/total\"\n}";

                     // Add blueprint prompts if available
                     if (BlueprintQuestions.Count > 0)
                     {
                         instructions += "\n\nThis paper has the following questions:\n";

                         foreach (var question in BlueprintQuestions)
                         {
                             instructions += $"\nQuestion {question.QuestionNumber}: {question.Marks} marks - {question.ExerciseTypeName}\n";

                             // Add the prompt text for this question type if available
                             if (!string.IsNullOrWhiteSpace(question.PromptText))
                             {
                                 instructions += $"Instructions for {question.ExerciseTypeName}: {question.PromptText}\n";
                             }
                             // Special case for Free Writing
                             else if (question.ExerciseTypeName.Contains("Free Writing") || question.ExerciseTypeName.Contains("Writing"))
                             {
                                 if (HasRubric)
                                 {
                                     instructions += "Use the provided rubric for evaluating the free writing section.\n";
                                 }
                                 else
                                 {
                                     instructions += "For free writing, evaluate clarity, coherence, grammar, vocabulary usage, and overall effectiveness of communication.\n";
                                 }
                             }
                         }
                     }

                     // System message with predefined instructions
                     userContent.Add(new SystemChatMessage(instructions));

                     // User message with image or extracted text
                     string studentAnswersText = "Check this student answer sheet";
                     if (!string.IsNullOrWhiteSpace(StudentAnswersPrompt))
                     {
                         studentAnswersText = StudentAnswersPrompt;
                     }

                     // Add PDF page information if applicable
                     if (uploadedFile.IsFromPdf)
                     {
                         studentAnswersText += $" (Page {uploadedFile.PageNumber} of {uploadedFile.TotalPages})";
                     }

                     if (UseDirectImageProcessing)
                     {
                         userContent.Add(new UserChatMessage(
                             ChatMessageContentPart.CreateTextPart(studentAnswersText),
                             ChatMessageContentPart.CreateImagePart(
                                 BinaryData.FromBytes(uploadedFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                             )
                         ));
                     }
                     else if (UseGoogleVisionExtraction)
                     {
                         userContent.Add(new UserChatMessage(
                             ChatMessageContentPart.CreateTextPart($"{studentAnswersText} with extracted text:\n\n{extractedText}")
                         ));
                     }

                     // Add answer sheet if available
                     if (AnswerSheetFiles.Count > 0)
                     {
                         string answerSheetText = "Here is the answer sheet for reference";
                         if (!string.IsNullOrWhiteSpace(AnswerSheetPrompt))
                         {
                             answerSheetText = AnswerSheetPrompt;
                         }

                         foreach (var answerSheetFile in AnswerSheetFiles)
                         {
                             // Add PDF page information if applicable
                             if (answerSheetFile.IsFromPdf)
                             {
                                 answerSheetText += $" (Page {answerSheetFile.PageNumber} of {answerSheetFile.TotalPages})";
                             }

                             userContent.Add(new UserChatMessage(
                                 ChatMessageContentPart.CreateTextPart(answerSheetText),
                                 ChatMessageContentPart.CreateImagePart(
                                     BinaryData.FromBytes(answerSheetFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                                 )
                             ));
                         }
                     }

                     // Add rubric if available
                     if (RubricFiles.Count > 0)
                     {
                         string rubricText = "Here is the rubric for reference";
                         if (!string.IsNullOrWhiteSpace(RubricPrompt))
                         {
                             rubricText = RubricPrompt;
                         }

                         foreach (var rubricFile in RubricFiles)
                         {
                             // Add PDF page information if applicable
                             if (rubricFile.IsFromPdf)
                             {
                                 rubricText += $" (Page {rubricFile.PageNumber} of {rubricFile.TotalPages})";
                             }

                             userContent.Add(new UserChatMessage(
                                 ChatMessageContentPart.CreateTextPart(rubricText),
                                 ChatMessageContentPart.CreateImagePart(
                                     BinaryData.FromBytes(rubricFile.FileData), "image/jpeg", imageDetailLevel: ChatImageDetailLevel.Low
                                 )
                             ));
                         }
                     }

                     // Send Request with cancellation token
                     var response = await client.CompleteChatAsync(userContent, requestOptions, _cancellationTokenSource.Token);

                     // Get JSON Response
                     string jsonResponse = response.Value.Content[0].Text;

                     // Parse JSON
                     var parsedResponse = JsonSerializer.Deserialize<StudentEvaluation>(jsonResponse);

                     // Create student and add to collection
                     var newStudent = new Student
                     {
                         StudentName = !string.IsNullOrWhiteSpace(CurrentStudentName) ? CurrentStudentName : parsedResponse.StudentName,
                         Feedback = parsedResponse.Feedback,
                         Marks = parsedResponse.Marks,
                         *//*ImageData = uploadedFile.FileData,
                         ImageFileName = uploadedFile.FileName,
                         Date = DateTime.Now,
                         AnalysisJson = jsonResponse*//*
                     };

                     Students.Add(newStudent);
                     FilterStudents();

                     // Clear the student name for next entry
                     CurrentStudentName = string.Empty;

                     // Select the newly added student
                     SelectedStudent = newStudent;
                 }

                 // Clean up temporary PDF files after processing
                 CleanupTempFiles();
             }
             catch (OperationCanceledException)
             {
                 // Operation was canceled by the user
                 MessageBox.Show("Processing was canceled.", "Canceled", MessageBoxButton.OK, MessageBoxImage.Information);

                 // Clean up temporary PDF files
                 CleanupTempFiles();
             }
             catch (Exception ex)
             {
                 MessageBox.Show("Error calculating results: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

                 // Clean up temporary PDF files
                 CleanupTempFiles();
             }
             finally
             {
                 IsProcessing = false;
                 _cancellationTokenSource = null;
             }
         }*/

        public void FilterStudents()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                FilteredStudents = new ObservableCollection<Student>(Students);
            }
            else
            {
                string query = SearchQuery.ToLower();
                FilteredStudents = new ObservableCollection<Student>(
                    Students.Where(s => 
                        (s.StudentName != null && s.StudentName.ToLower().Contains(query)) ||
                        (s.Feedback != null && s.Feedback.ToLower().Contains(query)) ||
                        (s.Marks != null && s.Marks.ToLower().Contains(query))
                    )
                );
            }
        }
        
        public void SetImagePath(string filePath)
        {
            try
            {
                var uploadedFile = new UploadedFile(filePath, FileType.StudentAnswer);
                UploadedFiles.Add(uploadedFile);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
            }
        }
        
        public async Task SetAnswerSheetPathAsync(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();
                
                if (extension == ".pdf")
                {
                    // Process PDF file
                    var pdfFiles = await _pdfProcessingService.ProcessPdfFileAsync(filePath, FileType.AnswerSheet);
                    
                    // Set page numbers and total pages
                    int totalPages = pdfFiles.Count;
                    for (int i = 0; i < totalPages; i++)
                    {
                        pdfFiles[i].PageNumber = i + 1;
                        pdfFiles[i].TotalPages = totalPages;
                    }
                    
                    // Clear existing answer sheets
                    AnswerSheetFiles.Clear();
                    
                    // Add all pages to the collection
                    foreach (var file in pdfFiles)
                    {
                        AnswerSheetFiles.Add(file);
                    }
                    
                    // Set the first page as the current answer sheet
                    if (pdfFiles.Count > 0)
                    {
                        AnswerSheetFile = pdfFiles[0];
                    }
                }
                else
                {
                    // Process regular image file
                    var answerSheetFile = new UploadedFile(filePath, FileType.AnswerSheet);
                    AnswerSheetFiles.Clear();
                    AnswerSheetFiles.Add(answerSheetFile);
                    AnswerSheetFile = answerSheetFile;
                }
                
                HasAnswerSheet = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading answer sheet: {ex.Message}");
            }
        }
        
        public void SetAnswerSheetPath(string filePath)
        {
            _ = SetAnswerSheetPathAsync(filePath);
        }
        
        public async Task SetRubricPathAsync(string filePath)
        {
            try
            {
                string extension = Path.GetExtension(filePath).ToLower();
                
                if (extension == ".pdf")
                {
                    // Process PDF file
                    var pdfFiles = await _pdfProcessingService.ProcessPdfFileAsync(filePath, FileType.Rubric);
                    
                    // Set page numbers and total pages
                    int totalPages = pdfFiles.Count;
                    for (int i = 0; i < totalPages; i++)
                    {
                        pdfFiles[i].PageNumber = i + 1;
                        pdfFiles[i].TotalPages = totalPages;
                    }
                    
                    // Clear existing rubrics
                    RubricFiles.Clear();
                    
                    // Add all pages to the collection
                    foreach (var file in pdfFiles)
                    {
                        RubricFiles.Add(file);
                    }
                    
                    // Set the first page as the current rubric
                    if (pdfFiles.Count > 0)
                    {
                        RubricFile = pdfFiles[0];
                    }
                }
                else
                {
                    // Process regular image file
                    var rubricFile = new UploadedFile(filePath, FileType.Rubric);
                    RubricFiles.Clear();
                    RubricFiles.Add(rubricFile);
                    RubricFile = rubricFile;
                }
                
                HasRubric = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rubric: {ex.Message}");
            }
        }
        
        public void SetRubricPath(string filePath)
        {
            _ = SetRubricPathAsync(filePath);
        }
        
        // Clean up temporary PDF files
        private void CleanupTempFiles()
        {
            try
            {
                // Get all files that are from PDFs
                var pdfFiles = new List<UploadedFile>();
                
                foreach (var file in UploadedFiles)
                {
                    if (file.IsFromPdf)
                    {
                        pdfFiles.Add(file);
                    }
                }
                
                foreach (var file in AnswerSheetFiles)
                {
                    if (file.IsFromPdf)
                    {
                        pdfFiles.Add(file);
                    }
                }
                
                foreach (var file in RubricFiles)
                {
                    if (file.IsFromPdf)
                    {
                        pdfFiles.Add(file);
                    }
                }
                
                // Clean up temporary files
                _pdfProcessingService.CleanupTempFiles(pdfFiles);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cleaning up temporary files: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T storage, T value, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value))
            {
                return false;
            }

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // Prompt Templates methods
        private async Task LoadSubjectsAsync()
        {
            try
            {
                var loadedSubjects = await _promptTemplateService.LoadSubjectsAsync();
                Subjects.Clear();
                
                foreach (var subject in loadedSubjects)
                {
                    Subjects.Add(subject);
                }
                
                if (Subjects.Count > 0)
                {
                    SelectedSubject = Subjects[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private bool CanSavePrompt()
        {
            return SelectedSubject != null && SelectedExerciseType != null;
        }
        
        private async void SavePrompt()
        {
            if (SelectedSubject != null && SelectedExerciseType != null)
            {
                try
                {
                    SelectedExerciseType.PromptText = CurrentPromptText;
                    await _promptTemplateService.SaveSubjectsAsync(Subjects);
                    MessageBox.Show($"Prompt saved for {SelectedSubject.Name} - {SelectedExerciseType.Name}", "Prompt Saved", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving prompt: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        
        private void ManageSubjects()
        {
            var dialog = new ManageSubjectsDialog(_promptTemplateService, Subjects);
            if (dialog.ShowDialog() == true)
            {
                // Refresh subjects
                _ = LoadSubjectsAsync();
            }
        }

        private async Task LoadModelParametersAsync()
        {
            try
            {
                ModelParameters = await ModelParameters.LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading model parameters: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private async void SaveModelParameters()
        {
            try
            {
                await ModelParameters.SaveAsync();
                MessageBox.Show("Model parameters saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving model parameters: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object parameter)
        {
            if (parameter == null && typeof(T).IsValueType)
                return false;
            
            return _canExecute == null || _canExecute((T)parameter);
        }

        public void Execute(object parameter)
        {
            _execute((T)parameter);
        }
    }
}
