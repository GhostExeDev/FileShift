using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FileShift;

namespace FileShift
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        #region File list
        // list for handling text files
        List<string> textFiles = new List<string> { ".txt", ".rtf", ".md", ".log"};
        // list for handling document files
        List<string> DocumentFiles = new List<string> { ".pdf", ".doc", ".docx", ".odt", ".wps"};
        // list for handling spread sheet files 
        List<string> SpreadSheets = new List<string> { ".xls", ".xlsx", ".csv", ".ods"};
        // power point presentations 
        List<string> PowerPoints = new List<string> { ".ppt", ".pptx", ".odp" };
        // image files 
        List<string> Images = new List<string> { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".svg", ".webp", ".tiff", ".ico" };
        // video files 
        List<string> Videos = new List<string> { ".mp4", ".mkv", ".avi", ".mov", ".wmv", ".webm", ".flv" };
        // audio files
        List<string> Audio = new List<string> { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" };
        // archive files
        List<string> archive = new List<string> { ".zip", ".rar", ".7z", ".tar", ".gz", ".iso" };
        // application files 
        List<string> apps = new List<string> { ".exe",  ".msi", ".bat", ".cmd", ".com" };
        // code files
        List<string> CodeFiles = new List<string> { ".cs", ".cpp", ".c", ".h", ".py", ".js", ".ts", ".html", ".css", ".java", ".php", ".sql" };
        // font files
        List<string> Fonts = new List<string> { ".ttf", ".otf", ".woff", ".woff2" };
        // model files 
        List<string> ModelFiles = new List<string> { ".obj", ".fbx", ".stl", ".blend", ".gltf", ".glb" };
        // design files 
        List<string> DesignFiles = new List<string> { ".psd", ".ai", ".eps", ".xcf", ".sketch" };
        // game creation files 
        List<string> Games = new List<string> { ".unity", ".unitypackage", ".asset", ".prefab", ".pak" };
        #endregion
        // Variable for holding folder path
        public string selectedPath = "";
        private int numOfFiles = 0;
        public string[] selectedFiles = null;
        public List<string> GroupedFiles = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void openFolderButton_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Select a folder to scan";
            dialog.ShowDialog();
            selectedPath = dialog.SelectedPath;
            string[] files = Directory.GetFiles(selectedPath);
            selectedFiles = files;
            folderSelectedPath.Text = selectedPath;
            int totalFiles = 0;
            // for each file in the array 
            foreach (string file in files) 
            { 
            
                fileListView.Items.Add(new System.IO.FileInfo(file));
                GroupedFiles.Add(file);
                totalFiles++;
            }
            totalFilesLabel.Content = $"Total Files: {totalFiles}";
        }

        private void homePage_Loaded(object sender, RoutedEventArgs e)
        {

        }
        private void HandleFiles(string file, List<string> type, string folderName)
        {
            string extension = System.IO.Path.GetExtension(file).ToLowerInvariant();

            if (type.Contains(extension))
            {
                string folder = System.IO.Path.Combine(selectedPath, folderName);

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string destination = System.IO.Path.Combine(folder, System.IO.Path.GetFileName(file));

                if (!System.IO.File.Exists(destination))
                {
                    System.IO.File.Move(file, destination);
                    numOfFiles++;
                }
            }
        }
        private void sortFilesButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (string file in selectedFiles)
            {
                string extension = System.IO.Path.GetExtension(file).ToLowerInvariant();
                try
                {
                    // Text Files
                    HandleFiles(file, textFiles, "Text");
                    // document files
                    HandleFiles(file, DocumentFiles, "Documents");
                    // spread sheets
                    HandleFiles(file, SpreadSheets, "Spreadsheets");
                    // power points
                    HandleFiles(file, PowerPoints, "Power Points");
                    // images
                    HandleFiles(file, Images, "Images");
                    // video files
                    HandleFiles(file, Videos, "Videos");
                    // audio files
                    HandleFiles(file, Audio, "Audio");
                    // archive files
                    HandleFiles(file, archive, "Archives");
                    //application files
                    HandleFiles(file, apps, "Applications");
                    // code files
                    HandleFiles(file, CodeFiles, "Code");
                    // font files
                    HandleFiles(file, Fonts, "Fonts");
                    // model files
                    HandleFiles(file, ModelFiles, "3D Models");
                    // design files
                    HandleFiles(file, DesignFiles, "Design");
                    // game files
                    HandleFiles(file, Games, "Games");
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message, "Warning");
                }
               
            }
            System.Windows.MessageBox.Show($"Total files moved: {numOfFiles}", "complete");
        }

        private void searchFilesButton_Click(object sender, RoutedEventArgs e)
        {
            SearchWindow searchWindow = new SearchWindow(this);
            searchWindow.Show();
        }

        private void deleteFileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (fileListView.SelectedIndex != -1)
                {
                    var selectedItem = (FileInfo)fileListView.SelectedItem;
                    string filePath = selectedItem.FullName;
                    System.IO.File.Delete(filePath);
                    fileListView.Items.Remove(fileListView.SelectedItem);
                }
            }
            catch(Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "Error");
            }
        }

        private void openFileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (fileListView.SelectedIndex != -1)
                {
                    var selectedItem = (FileInfo)fileListView.SelectedItem;
                    string filePath = selectedItem.FullName;
                    Process.Start(filePath);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}
