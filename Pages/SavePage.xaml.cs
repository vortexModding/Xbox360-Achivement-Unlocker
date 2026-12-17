using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Controls;
using X360.IO;
using X360.STFS;
using Xbox360_Achivement_Unlocker;
using Xbox360_Achivement_Unlocker.Util;

namespace Xbox360_Achivement_Unlocker.Pages
{
    public partial class SavePage : UserControl
    {
        private readonly AppViewModel _appViewModel;
        public SavePage(AppViewModel appViewModel)
        {
            InitializeComponent();
            _appViewModel = appViewModel;
        }

        bool CheckBeforSave()
        {
            Debug.WriteLine("Verifying Hash Structure... (Give it a few minutes)");
            Verified[] xVeri = _appViewModel.XboxProfileData.VerifyHashTables();
            Debug.WriteLine("Hash Structure checked");

            for (int i = 0; i < xVeri.Length; i++)
            {
                Debug.WriteLine("Hash Table Index " + i + " -> InputLocale: " + xVeri[i].InputLocale.ToString("X") + " / VerifyLocale: " + xVeri[i].VerifyLocale.ToString("X") + " / IsValid: " + xVeri[i].IsValid.ToString() +"\n");
                
                if(!xVeri[i].IsValid)
                    return false;
                
            }

            Debug.WriteLine("Verifying Header...");

            xVeri = _appViewModel.XboxProfileData.VerifyHeader();

            Debug.WriteLine("Header checked");

            foreach (Verified x in xVeri)
            {
                Debug.WriteLine("Header  -> InputLocale: " + x.InputLocale.ToString("X") + " / VerifyLocale: " + x.VerifyLocale.ToString("X") + " / IsValid: " + x.IsValid.ToString() + "\n");
                if (!x.IsValid)
                    return false;
            }


            return true;
        }
        

        private bool SaveProfileFile()
        {
            Debug.WriteLine("Writing to package");

            RSAParams publicKV = new RSAParams(KeyVaultData.KeyVaultRawByte);

            if (!publicKV.Valid)
            {
                MessageBox.Show("Impossible de charger le KV.");
                return false;
            }

            if (!_appViewModel.XboxProfileData.FlushPackage(publicKV))
            {
                MessageBox.Show("Échec de l’écriture du package.");
                return false;
            }

            Debug.WriteLine("Package fixed");
            return true;
        }

        private bool BackupProfileFile()
        {
            try
            {
                if (_appViewModel.BackupBufferFile == null)
                    throw new InvalidOperationException("No backup buffer file available.");

                if (string.IsNullOrWhiteSpace(_appViewModel.PathProfileFile))
                    throw new InvalidOperationException("No profile file path available.");

                string backupDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
                Directory.CreateDirectory(backupDirectory);

                string profileName = Path.GetFileNameWithoutExtension(_appViewModel.PathProfileFile);
                string timestamp = DateTime.Now.ToString("dd-MM-yy HH-mm-ss");
                string backupPath = Path.Combine(backupDirectory, $"[{timestamp}]{profileName}.bak");

                File.WriteAllBytes(backupPath, _appViewModel.BackupBufferFile.ToArray());
                Debug.WriteLine($"Backup saved to {backupPath}");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to create backup: {ex.Message}");
                return false;
            }
        }

        private void SaveProfileToFile(string destinationPath)
        {
            if (_appViewModel.XboxProfileData == null)
                throw new InvalidOperationException("Aucun fichier de profil chargé.");

            if (string.IsNullOrWhiteSpace(destinationPath))
                throw new ArgumentException("Le chemin de destination est vide.", nameof(destinationPath));

            File.WriteAllBytes(destinationPath, _appViewModel.XboxProfileData.GetPackageBytes());
            _appViewModel.PathProfileFile = destinationPath;
            _appViewModel.ProfileIsModified = false;
        }

        private void SaveProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_appViewModel.ProfileIsLoaded || _appViewModel.XboxProfileData == null)
            {
                MessageBox.Show("Please load a profile first.", "Save Profile", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_appViewModel.ProfileIsModified)
            {
                MessageBox.Show("No changes have been made to the profile. There is nothing to save.", "Save Profile", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Save Xbox Profile File",
                Filter = "All Files (*.*)|*.*",
                FileName = System.IO.Path.GetFileName(_appViewModel.PathProfileFile),
                InitialDirectory = System.IO.Path.GetDirectoryName(_appViewModel.PathProfileFile)
            };

            if (saveFileDialog.ShowDialog() != true)
                return;

            try
            {
                if (!SaveProfileFile())
                {
                    MessageBox.Show("Failed to save profile. Please check the log for details.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!CheckBeforSave())
                {
                    MessageBox.Show("Hash structure verification failed. Cannot save profile.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!BackupProfileFile())
                {
                    MessageBox.Show("Failed to create profile backup. The profile was not saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                SaveProfileToFile(saveFileDialog.FileName);
                MessageBox.Show("Profile saved successfully.", "Save Profile", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save profile: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
