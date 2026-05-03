using CATAPP;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UtilitiesDocs.ViewModels;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace UtilitiesDocs.Views
{
    public sealed partial class RemovePasswordPage : Page
    {
        public RemovePasswordPage()
        {
            this.InitializeComponent();
        }

        private async void OnAddFilesClicked(object sender, RoutedEventArgs e)
        {
            var window = (Application.Current as App)?.MainWindow;
            if (window == null)
            {
                return;
            }

            var picker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.List,
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary
            };
            picker.FileTypeFilter.Add(".pdf");

            var hwnd = WindowNative.GetWindowHandle(window);
            InitializeWithWindow.Initialize(picker, hwnd);

            var files = await picker.PickMultipleFilesAsync();
            if (files != null && files.Count > 0)
            {
                ViewModel.AddFiles(files);
            }
        }

        private void OnClearClicked(object sender, RoutedEventArgs e)
        {
            ViewModel.Files.Clear();
            ViewModel.StatusMessage = string.Empty;
        }

        private void OnCurrentPasswordChanged(object sender, RoutedEventArgs e)
        {
            ViewModel.CurrentPassword = CurrentPasswordBox.Password;
        }

        private void OnNewPasswordChanged(object sender, RoutedEventArgs e)
        {
            ViewModel.NewPassword = NewPasswordBox.Password;
        }

        private void OnConfirmPasswordChanged(object sender, RoutedEventArgs e)
        {
            ViewModel.ConfirmPassword = ConfirmPasswordBox.Password;
        }

        private async void OnRemovePasswordsClicked(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Files.Count == 0)
            {
                ViewModel.StatusMessage = "No files selected.";
                return;
            }

            var outputPaths = await PickOutputPathsAsync("_unlocked");
            if (outputPaths.Count == 0)
            {
                ViewModel.StatusMessage = "Operation canceled.";
                return;
            }

            await ViewModel.RemovePasswordsAsync(outputPaths);
        }

        private async void OnProtectFilesClicked(object sender, RoutedEventArgs e)
        {
            if (ViewModel.Files.Count == 0)
            {
                ViewModel.StatusMessage = "No files selected.";
                return;
            }

            var outputPaths = await PickOutputPathsAsync("_protected");
            if (outputPaths.Count == 0)
            {
                ViewModel.StatusMessage = "Operation canceled.";
                return;
            }

            await ViewModel.ProtectPdfsAsync(outputPaths);
        }

        private async Task<IReadOnlyList<string>> PickOutputPathsAsync(string suffix)
        {
            var window = (Application.Current as App)?.MainWindow;
            if (window == null)
            {
                return Array.Empty<string>();
            }

            var currentFiles = ViewModel.Files.ToList();
            var hwnd = WindowNative.GetWindowHandle(window);

            if (currentFiles.Count == 1)
            {
                var sourceFile = currentFiles[0];

                var savePicker = new FileSavePicker
                {
                    SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                    SuggestedFileName = $"{Path.GetFileNameWithoutExtension(sourceFile.Name)}{suffix}"
                };

                savePicker.FileTypeChoices.Add("PDF Document", new List<string> { ".pdf" });

                InitializeWithWindow.Initialize(savePicker, hwnd);

                var savedFile = await savePicker.PickSaveFileAsync();
                return savedFile == null
                    ? Array.Empty<string>()
                    : new[] { savedFile.Path };
            }

            var folderPicker = new FolderPicker
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary
            };
            folderPicker.FileTypeFilter.Add("*");

            InitializeWithWindow.Initialize(folderPicker, hwnd);

            var folder = await folderPicker.PickSingleFolderAsync();
            if (folder == null)
            {
                return Array.Empty<string>();
            }

            return currentFiles
                .Select(file => Path.Combine(
                    folder.Path,
                    $"{Path.GetFileNameWithoutExtension(file.Name)}{suffix}{Path.GetExtension(file.Name)}"))
                .ToList();
        }
    }
}
