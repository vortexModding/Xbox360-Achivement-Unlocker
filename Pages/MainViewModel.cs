using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using X360;
using X360.FATX;
using X360.GDFX;
using X360.IO;
using X360.Media;
using X360.Other;
using X360.Profile;
using X360.STFS;
using X360.SVOD;

namespace Xbox360_Achivement_Unlocker
{
    public class AppViewModel : INotifyPropertyChanged
    {
        //GLOBAL VAR
        public MemoryStream? CurrentBufferFile;
        public MemoryStream? BackupBufferFile;
        public string _gamertag = "";
        public string PathProfileFile = "";
        public uint _gamerscore = 0;
        public bool ProfileIsModified = false;

        //public List<string> Files = new List<string>();
        public List<TitlePlayedEntry> ProfileGamesList = new List<TitlePlayedEntry>();
        public STFSPackage? XboxPackageFile;
        public ProfilePackage? XboxProfileData;
        public TitlePlayedEntry? titlePlayedSelected;
        public GameGPD? CurrentGameGPD;
        public FileEntry? CurrentFileEntry;
        public bool ProfileIsLoaded = false;
        //game list page
        public bool GamePageIsIni = false;
        public string Gamertag
        {
            get => _gamertag;
            set
            {
                _gamertag = value;
                OnPropertyChanged();
            }
        }

        public uint Gamerscore
        {
            get => _gamerscore;
            set
            {
                _gamerscore = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(
            [CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }

        public List<TitlePlayedEntry> GetGamesFromProfile(ProfilePackage xprof)
        {
            if (xprof == null || !xprof.HasDashGPD)
                throw new InvalidOperationException("Aucun profil valide n'est chargé.");

            List<TitlePlayedEntry> games = new List<TitlePlayedEntry>();

            foreach (TitlePlayedEntry game in xprof.UserGPD.TitlesPlayed)
                games.Add(game);

            return games;
        }

        public bool UpdateTitlesPlayed(DateTime newDateTime, uint id)
        {
            if (XboxProfileData == null || !XboxProfileData.HasDashGPD)
                throw new InvalidOperationException("Aucun profil valide n'est chargé.");

            TitlePlayedEntry? entry = XboxProfileData.UserGPD.TitlesPlayed
                .FirstOrDefault(title => title.TitleID == id);

            if (entry == null)
                return false;

            entry.LastLoadedDT = newDateTime;
            if (!entry.Update() || !XboxProfileData.SaveDashMemory())
                return false;

            ProfileIsModified = true;
            return true;
        }
    }
}