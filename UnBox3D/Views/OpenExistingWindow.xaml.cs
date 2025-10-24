using System;
using System.IO;
using System.Windows;
using IOPath = System.IO.Path;          // avoid clash with Shapes.Path
// no using System.Windows.Forms;

namespace UnBox3D.Views
{
    public partial class OpenExistingWindow : Window
    {
        // nullable because no value until user picks something
        public string? ImportedFilePath { get; private set; }
        private string? _pickedPath;

        public OpenExistingWindow()
        {
            InitializeComponent();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select project or model",
                DefaultExt = ".ub3d",
                Filter =
                    "UnBox3D Project (*.ub3d)|*.ub3d|" +
                    "3D Models (*.obj;*.fbx;*.stl;*.glb;*.gltf)|*.obj;*.fbx;*.stl;*.glb;*.gltf|" +
                    "All files (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            var defaultDir = IOPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "UnBox3D", "Projects");
            if (Directory.Exists(defaultDir))
                dlg.InitialDirectory = defaultDir;

            if (dlg.ShowDialog(this) == true)
            {
                _pickedPath = dlg.FileName;
                PathBox.Text = _pickedPath;
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_pickedPath) || !File.Exists(_pickedPath))
            {
                System.Windows.MessageBox.Show(this,
                    "Please choose a valid file first.",
                    "UnBox3D", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var projectsDir = IOPath.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "UnBox3D", "Projects");
                Directory.CreateDirectory(projectsDir);

                var destPath = IOPath.Combine(projectsDir, IOPath.GetFileName(_pickedPath));
                File.Copy(_pickedPath, destPath, overwrite: true);
                
                ImportedFilePath = destPath;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(this,
                    $"Failed to import file:\n{ex.Message}",
                    "UnBox3D", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
