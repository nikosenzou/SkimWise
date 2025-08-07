using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using ResultsGenerator.Models;
using PdfiumViewer;

namespace ResultsGenerator.Services
{
    public class PdfProcessingService
    {
        // Directory for temporary image storage
        private readonly string _tempDirectory;
        
        public PdfProcessingService()
        {
            // Create a temp directory in the application folder
            _tempDirectory = Path.Combine(Path.GetTempPath(), "ResultsGenerator", "TempPdfImages");
            
            // Ensure the directory exists
            if (!Directory.Exists(_tempDirectory))
            {
                Directory.CreateDirectory(_tempDirectory);
            }
        }
        
        /// <summary>
        /// Converts a PDF file to a list of image files
        /// </summary>
        /// <param name="pdfFilePath">Path to the PDF file</param>
        /// <returns>List of paths to the generated image files</returns>
        public async Task<List<string>> ConvertPdfToImagesAsync(string pdfFilePath)
        {
            return await Task.Run(() =>
            {
                var imagePaths = new List<string>();
                
                try
                {
                    // Use PdfiumViewer directly
                    using (var document = PdfiumViewer.PdfDocument.Load(pdfFilePath))
                    {
                        int pageCount = document.PageCount;
                        
                        for (int i = 0; i < pageCount; i++)
                        {
                            // Render the page at a reasonable DPI
                            using (var image = document.Render(i, 300, 300, true))
                            {
                                // Create a unique filename for the image
                                string imageFileName = $"{Path.GetFileNameWithoutExtension(pdfFilePath)}_page_{i + 1}.jpg";
                                string imagePath = Path.Combine(_tempDirectory, imageFileName);
                                
                                // Save the image as JPEG
                                image.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                                imagePaths.Add(imagePath);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error converting PDF to images: {ex.Message}");
                    
                    // Fallback method - create a placeholder image with text
                    try
                    {
                        // Create a placeholder image
                        using (var bitmap = new Bitmap(800, 600))
                        using (var graphics = Graphics.FromImage(bitmap))
                        {
                            // Fill background
                            graphics.Clear(Color.White);
                            
                            // Draw text
                            using (var font = new Font("Arial", 16))
                            {
                                string message = $"PDF Preview not available.\nFile: {Path.GetFileName(pdfFilePath)}\nError: {ex.Message}";
                                graphics.DrawString(message, font, Brushes.Red, 50, 50);
                            }
                            
                            // Save as image
                            string imageFileName = $"{Path.GetFileNameWithoutExtension(pdfFilePath)}_error.jpg";
                            string imagePath = Path.Combine(_tempDirectory, imageFileName);
                            bitmap.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                            imagePaths.Add(imagePath);
                        }
                        
                        return imagePaths;
                    }
                    catch
                    {
                        // If even the fallback fails, rethrow the original exception
                        throw;
                    }
                }
                
                return imagePaths;
            });
        }
        
        /// <summary>
        /// Reads a PDF file and converts it to a list of UploadedFile objects
        /// </summary>
        /// <param name="pdfFilePath">Path to the PDF file</param>
        /// <param name="fileType">Type of file (student answer, answer sheet, rubric)</param>
        /// <returns>List of UploadedFile objects</returns>
        public async Task<List<UploadedFile>> ProcessPdfFileAsync(string pdfFilePath, FileType fileType)
        {
            var uploadedFiles = new List<UploadedFile>();
            
            try
            {
                // Convert PDF to images
                var imagePaths = await ConvertPdfToImagesAsync(pdfFilePath);
                
                // Create UploadedFile objects for each image
                foreach (var imagePath in imagePaths)
                {
                    var fileData = File.ReadAllBytes(imagePath);
                    var fileName = Path.GetFileName(imagePath);
                    
                    // Create a new UploadedFile with the PDF source info
                    var uploadedFile = new UploadedFile(fileData, fileName, fileType)
                    {
                        SourcePdfPath = pdfFilePath,
                        IsFromPdf = true,
                        TempImagePath = imagePath
                    };
                    
                    uploadedFiles.Add(uploadedFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error processing PDF file: {ex.Message}");
                
                // Create a single error image
                try
                {
                    // Create a placeholder image
                    using (var bitmap = new Bitmap(800, 600))
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        // Fill background
                        graphics.Clear(Color.White);
                        
                        // Draw text
                        using (var font = new Font("Arial", 16))
                        {
                            string message = $"PDF Processing Failed\nFile: {Path.GetFileName(pdfFilePath)}\nError: {ex.Message}\n\nPlease try using an image file instead.";
                            graphics.DrawString(message, font, Brushes.Red, 50, 50);
                        }
                        
                        // Save as image
                        string imageFileName = $"{Path.GetFileNameWithoutExtension(pdfFilePath)}_error.jpg";
                        string imagePath = Path.Combine(_tempDirectory, imageFileName);
                        bitmap.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        
                        // Create UploadedFile
                        var fileData = File.ReadAllBytes(imagePath);
                        var uploadedFile = new UploadedFile(fileData, imageFileName, fileType)
                        {
                            SourcePdfPath = pdfFilePath,
                            IsFromPdf = true,
                            TempImagePath = imagePath
                        };
                        
                        uploadedFiles.Add(uploadedFile);
                    }
                    
                    return uploadedFiles;
                }
                catch
                {
                    // If even the fallback fails, rethrow the original exception
                    throw;
                }
            }
            
            return uploadedFiles;
        }
        
        /// <summary>
        /// Cleans up temporary image files
        /// </summary>
        /// <param name="files">List of UploadedFile objects to clean up</param>
        public void CleanupTempFiles(List<UploadedFile> files)
        {
            foreach (var file in files)
            {
                if (file.IsFromPdf && !string.IsNullOrEmpty(file.TempImagePath) && File.Exists(file.TempImagePath))
                {
                    try
                    {
                        File.Delete(file.TempImagePath);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error deleting temp file {file.TempImagePath}: {ex.Message}");
                    }
                }
            }
        }
    }
} 