using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using UtilitiesDocs.Services.Pdf;
using Windows.Storage;
using System.Linq;
using System.Collections.Generic;

namespace UtilitiesDocs.ViewModels
{
    public partial class RemovePasswordViewModel : ObservableObject
    {
        private readonly PdfService _pdfService;

        public RemovePasswordViewModel()
        {
            _pdfService = new PdfService();
            Files = new ObservableCollection<StorageFile>();
            _currentPassword = string.Empty;
            _newPassword = string.Empty;
            _confirmPassword = string.Empty;
            _statusMessage = string.Empty;
        }

        private ObservableCollection<StorageFile> _files;
        public ObservableCollection<StorageFile> Files
        {
            get => _files;
            set => SetProperty(ref _files, value);
        }

        private string _currentPassword;
        public string CurrentPassword
        {
            get => _currentPassword;
            set => SetProperty(ref _currentPassword, value);
        }

        private string _newPassword;
        public string NewPassword
        {
            get => _newPassword;
            set => SetProperty(ref _newPassword, value);
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public void AddFiles(IEnumerable<StorageFile> newFiles)
        {
            foreach (var file in newFiles)
            {
                if (!Files.Any(f => f.Path == file.Path))
                {
                    Files.Add(file);
                }
            }
        }

        public async Task RemovePasswordsAsync(IReadOnlyList<string> outputPaths)
        {
            if (string.IsNullOrWhiteSpace(CurrentPassword))
            {
                StatusMessage = "Please enter the current password.";
                return;
            }

            if (Files.Count == 0)
            {
                StatusMessage = "No files selected.";
                return;
            }

            if (outputPaths.Count != Files.Count)
            {
                StatusMessage = "Output path count does not match selected files.";
                return;
            }

            await ExecuteBatchAsync(
                outputPaths,
                (inputPath, outputPath) => _pdfService.RemovePassword(inputPath, outputPath, CurrentPassword),
                "Completed");
        }

        public async Task ProtectPdfsAsync(IReadOnlyList<string> outputPaths)
        {
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                StatusMessage = "Please enter the new password.";
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                StatusMessage = "The password confirmation does not match.";
                return;
            }

            if (Files.Count == 0)
            {
                StatusMessage = "No files selected.";
                return;
            }

            if (outputPaths.Count != Files.Count)
            {
                StatusMessage = "Output path count does not match selected files.";
                return;
            }

            await ExecuteBatchAsync(
                outputPaths,
                (inputPath, outputPath) => _pdfService.ProtectPdf(inputPath, outputPath, NewPassword),
                "Completed");
        }

        private async Task ExecuteBatchAsync(
            IReadOnlyList<string> outputPaths,
            Func<string, string, bool> operation,
            string completedMessage)
        {
            try
            {
                IsBusy = true;
                StatusMessage = "Processing...";

                var currentFiles = Files.ToList();
                int successCount = 0;
                int failCount = 0;

                await Task.Run(() =>
                {
                    for (int i = 0; i < currentFiles.Count; i++)
                    {
                        bool result = operation(currentFiles[i].Path, outputPaths[i]);
                        if (result)
                        {
                            successCount++;
                        }
                        else
                        {
                            failCount++;
                        }
                    }
                });

                StatusMessage = $"{completedMessage}. Success: {successCount}, Failed: {failCount}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
