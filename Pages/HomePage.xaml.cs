using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using X360;
using X360.FATX;
using X360.GDFX;
using X360.IO;
using X360.Media;
using X360.Other;
using X360.Profile;
using X360.STFS;
using X360.SVOD;
using Xbox360_Achivement_Unlocker;
using Microsoft.Win32;
using System.IO;

namespace Xbox360_Achivement_Unlocker.Pages
{
    public partial class HomePage : UserControl
    {
        private readonly AppViewModel _appViewModel;

        public HomePage(AppViewModel appViewModel)
        {
            InitializeComponent();
            _appViewModel = appViewModel;
        }

        private void IniProfile(MemoryStream BufferFile)
        {
            try
            {
                if (VariousFunctions.ReadFileTypeMemory(BufferFile) == XboxFileType.STFS)
                {

                    LogRecord x = new LogRecord();
                    STFSPackage xPackage = new STFSPackage(BufferFile, x);
                    if (!xPackage.ParseSuccess)
                        return;

                    _appViewModel.XboxProfileData = new ProfilePackage(ref xPackage);
                    _appViewModel.XboxPackageFile = null;
                    _appViewModel.XboxProfileData.RemovePhDAT();

                    if (_appViewModel.XboxProfileData.HasValidAccount)
                    {
                        if (_appViewModel.XboxProfileData.UserFile.IsLiveEnabled)
                        {
                            XuidTextBox.Text = Convert.ToHexString(VariousFunctions.EndianConvert(BitConverter.GetBytes(_appViewModel.XboxProfileData.UserFile.XUID)));
                        }
                        GamertagTextBox.Text = _appViewModel.XboxProfileData.UserFile.GetGamertag();
                        Debug.WriteLine("Account loaded");
                    }
                    else
                    {
                        MessageBox.Show("This file does not have a valid user account, therefore, account block editing is disabled");
                    }


                    if (_appViewModel.XboxProfileData.HasDashGPD)
                    {
                        UserInfo xInfo = _appViewModel.XboxProfileData.GetUserStrings();

                        if (xInfo.Location != null)
                            LocationTextBox.Text = xInfo.Location;

                        //Get G Score
                        TotalGscore.Text = _appViewModel.XboxProfileData.UserGPD.CalculateGamerScoreTotal().ToString() + " / " + _appViewModel.XboxProfileData.UserGPD.CalculateGamerScorePossible().ToString() + "G";
                        TotalAchivement.Text = _appViewModel.XboxProfileData.UserGPD.CalculateAchievementsTotal().ToString() + " / " + _appViewModel.XboxProfileData.UserGPD.CalculateAchievementsPossible().ToString();
                        _appViewModel.ProfileGamesList = _appViewModel.GetGamesFromProfile(_appViewModel.XboxProfileData);
                        TotalGame.Text = _appViewModel.ProfileGamesList.Count.ToString();


                        Debug.WriteLine("Profile loaded");

                        _appViewModel.ProfileIsLoaded = true;
                    }
                    else
                        MessageBox.Show("This file does not have valid Xbox Profile information");

                    
                    if (!_appViewModel.XboxProfileData.IsValidProfile)
                    {
                        if (_appViewModel.XboxProfileData.HasValidAccount && !_appViewModel.XboxProfileData.HasDashGPD)
                            MessageBox.Show("This file does not have valid Dash information, therefore achievement modding is disabled");
                        else if (!_appViewModel.XboxProfileData.HasValidAccount && _appViewModel.XboxProfileData.HasDashGPD)
                            MessageBox.Show("This file does not have a valid user account, therefore, account block editing is disabled");
                        else
                        {
                            MessageBox.Show("This file has no valid user information, profile - specific editing is disabled");
                        }
                    }

                }
                else
                    MessageBox.Show("Error: Unknown file");

            }
            catch (Exception x) { MessageBox.Show(x.Message); }
        }

        private void ClearProfile()
        {
            GamertagTextBox.Clear();
            XuidTextBox.Clear();
            GamerscoreTextBox.Clear();
            LocationTextBox.Clear();

            _appViewModel._gamertag = "";
            _appViewModel._gamerscore = 0;
            _appViewModel.ProfileGamesList.Clear();
            _appViewModel.XboxPackageFile = null;
            _appViewModel.XboxProfileData = null;
            _appViewModel.Gamertag = "";
            _appViewModel.Gamerscore = 0;
            _appViewModel.titlePlayedSelected = null;
            _appViewModel.CurrentGameGPD = null;
            _appViewModel.CurrentFileEntry = null;
            _appViewModel.CurrentBufferFile = null;
            _appViewModel.PathProfileFile = "";

            _appViewModel.ProfileIsModified = false;
            _appViewModel.ProfileIsLoaded = false;
            _appViewModel.GamePageIsIni = false;
        }
        private void LoadProfile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Open an Xbox Profile File";
            openFileDialog.Filter = "All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == false)
                return;
            

            if (openFileDialog.FileName == null /*|| _appViewModel.Files.Contains(openFileDialog.FileName)*/)
                return;

            if(!File.Exists(openFileDialog.FileName))
            {
                MessageBox.Show("Error: File does not exist.");
                return;
            }

            _appViewModel.CurrentBufferFile = new MemoryStream(File.ReadAllBytes(openFileDialog.FileName));

            if (_appViewModel.CurrentBufferFile.Length == 0)
            {
                MessageBox.Show("Error: Unable to read the selected file.");
                return;
            }
            _appViewModel.PathProfileFile = openFileDialog.FileName;
            IniProfile(_appViewModel.CurrentBufferFile);
        }

        private void ClearFields_Click(object sender, RoutedEventArgs e)
        {
            ClearProfile();
        }
    }
}
