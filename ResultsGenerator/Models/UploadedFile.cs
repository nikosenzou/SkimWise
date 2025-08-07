using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace ResultsGenerator.Models
{
    public enum FileType
    {
        StudentAnswer,
        AnswerSheet,
        Rubric
    }

    public class UploadedFile
    {
        public string FilePath { get; set; }
        public string FileName { get; private set; }
        public BitmapImage ImageSource { get; private set; }
        public BitmapImage Thumbnail { get; private set; }
        public byte[] FileData { get; private set; }
        public FileType Type { get; set; }
        
        // PDF-related properties
        public bool IsFromPdf { get; set; }
        public string SourcePdfPath { get; set; }
        public string TempImagePath { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }

        public UploadedFile(string filePath, FileType type = FileType.StudentAnswer)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found", filePath);

            FilePath = filePath;
            FileName = Path.GetFileName(filePath);
            Type = type;
            
            LoadFile();
        }
        
        // Constructor for creating from PDF-generated images
        public UploadedFile(byte[] fileData, string fileName, FileType type = FileType.StudentAnswer)
        {
            if (fileData == null || fileData.Length == 0)
                throw new ArgumentException("File data cannot be empty", nameof(fileData));
                
            FileData = fileData;
            FileName = fileName;
            Type = type;
            
            // Create image source and thumbnail from the provided data
            CreateImageSource();
        }

        private void LoadFile()
        {
            // Load file data
            FileData = File.ReadAllBytes(FilePath);
            
            CreateImageSource();
        }
        
        private void CreateImageSource()
        {
            // Create image source for preview
            ImageSource = new BitmapImage();
            using (var stream = new MemoryStream(FileData))
            {
                stream.Position = 0;
                ImageSource.BeginInit();
                ImageSource.CacheOption = BitmapCacheOption.OnLoad;
                ImageSource.StreamSource = stream;
                ImageSource.EndInit();
                ImageSource.Freeze();
            }
            
            // Create thumbnail for the UI lists
            Thumbnail = new BitmapImage();
            using (var stream = new MemoryStream(FileData))
            {
                stream.Position = 0;
                Thumbnail.BeginInit();
                Thumbnail.CacheOption = BitmapCacheOption.OnLoad;
                Thumbnail.StreamSource = stream;
                Thumbnail.DecodePixelWidth = 100; // Set a smaller size for thumbnails
                Thumbnail.EndInit();
                Thumbnail.Freeze();
            }
        }
        
        // Display name that shows PDF page info if applicable
        public string DisplayName
        {
            get
            {
                if (IsFromPdf && TotalPages > 1)
                {
                    return $"{Path.GetFileNameWithoutExtension(SourcePdfPath)} (Page {PageNumber} of {TotalPages})";
                }
                return FileName;
            }
        }
    }
} 