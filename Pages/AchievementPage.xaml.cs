using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using X360.Other;
using X360.Profile;
using X360.STFS;
using Xbox360_Achivement_Unlocker;

namespace Xbox360_Achivement_Unlocker.Pages
{
    public partial class AchievementPage : UserControl
    {
        private readonly ObservableCollection<AchievementItem> _achievements = new();
        private ICollectionView? _achievementsView;
        private readonly AppViewModel _appViewModel;
        public AchievementPage(AppViewModel appViewModel)
        {
            InitializeComponent();
            _appViewModel = appViewModel;

        }

        private void AchievementPage_Loaded(object sender, RoutedEventArgs e)
        {
            IniListAchievements();

        }

        private void IniListAchievements()
        {
            if(_appViewModel.titlePlayedSelected == null || _appViewModel.XboxProfileData == null)
            {
                MessageBox.Show("No game selected. Please select a game from the Game List first.", "Achievements", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            FileEntry entry;
            _appViewModel.CurrentGameGPD = _appViewModel.XboxProfileData.ReadGameMemory(_appViewModel.titlePlayedSelected.TitleID,out entry);
            _appViewModel.CurrentFileEntry = entry;

            if (_appViewModel.CurrentGameGPD == null)
                return;


             foreach (var achievement in _appViewModel.CurrentGameGPD.Achievements)
            {

                ComboBox status = new ComboBox();
                status.Items.Add(new ComboBoxItem { Content = "Locked" });
                status.Items.Add(new ComboBoxItem { Content = "Unlocked offline" });
                status.Items.Add(new ComboBoxItem { Content = "Unlocked online" });
                DateTime dateAchieved;

                switch (achievement.LockType)
                {
                    case FlagType.Locked:            
                        dateAchieved = DateTime.MinValue;
                        status.SelectedIndex = 0;
                        break;
                    case FlagType.UnlockedOffline:
                        status.SelectedIndex = 1;
                        status.IsEnabled = false;
                        dateAchieved = achievement.UnlockTime;
                        break;
                    case FlagType.UnlockedOnline:
                        status.SelectedIndex = 2;
                        status.IsEnabled = false;
                        dateAchieved = achievement.UnlockTime;
                        break;
                    default:
                        status.SelectedIndex = -1;
                        status.IsEnabled = false;
                        dateAchieved = DateTime.MinValue;
                        break;
                }


                _achievements.Add(new AchievementItem(achievement.Title,achievement.Worth,status,dateAchieved,achievement.LockType == FlagType.Locked));
            }

            RefreshAchivementGrid();
        }

        private void RefreshAchivementGrid()
        {
            _achievementsView = CollectionViewSource.GetDefaultView(_achievements);
            _achievementsView.SortDescriptions.Add(new SortDescription(nameof(AchievementItem.DateAchieved), ListSortDirection.Descending));
            _achievementsView.Filter = FilterAchievement;
            AchievementsGrid.ItemsSource = _achievementsView;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _achievementsView?.Refresh();
        }

        private void AchievementsGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            //if (e.Column.Header?.ToString() == "Date Achieved")
            //    Dispatcher.BeginInvoke(new Action(() => RefreshAchivementGrif()), System.Windows.Threading.DispatcherPriority.Background);
        }

        private bool FilterAchievement(object item)
        {
            if (item is not AchievementItem achievement)
                return false;

            string query = SearchBox?.Text?.Trim() ?? string.Empty;
            if (query.Length == 0)
                return true;

            return achievement.Title.Contains(query, StringComparison.OrdinalIgnoreCase);// ||
                   //achievement.Status.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            _achievementsView?.Refresh();
            if (_achievementsView != null)
            {
                _achievementsView.SortDescriptions.Add(new SortDescription(nameof(AchievementItem.DateAchieved), ListSortDirection.Descending));
            }
        }
        public string Status { get; set; } = string.Empty;
        private sealed class AchievementItem : INotifyPropertyChanged
        {
            private DateTime _dateAchieved;

            public AchievementItem(string title, uint gamerscore, ComboBox status, DateTime dateAchieved, bool canEditDate)
            {
                Title = title;
                Gamerscore = gamerscore;
                Status = status;
                _dateAchieved = dateAchieved;
                CanEditDate = canEditDate;
            }

            public string Title { get; }
            public uint Gamerscore { get; }

            public ComboBox Status { get; }

            public bool CanEditDate { get; }

            public DateTime DateAchieved
            {
                get => _dateAchieved;
                private set
                {
                    if (_dateAchieved == value)
                        return;

                    _dateAchieved = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DateAchievedText));
                }
            }

            public string DateAchievedText
            {
                get => DateAchieved.ToString("dd/MM/yy HH:mm:ss", CultureInfo.InvariantCulture);
                set
                {
                    if (!CanEditDate)
                        return;

                    if (!DateTime.TryParseExact(value, "dd/MM/yy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                        throw new FormatException("Enter the date and time as dd/MM/yy HH:mm:ss.");

                    DateAchieved = parsedDate;
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private bool SaveGPD_Buffer()
        {
            var game = _appViewModel.CurrentGameGPD;

            foreach (var item in _achievements)
            {
                var achievement = game.Achievements.FirstOrDefault(a => a.Title == item.Title);

                if (achievement == null)
                    continue;

                FlagType newStatus;
                switch (item.Status.SelectedIndex)
                {
                    case 0:
                        newStatus = FlagType.Locked;
                        break;
                    case 1:
                        newStatus = FlagType.UnlockedOffline;
                        break;
                    case 2:
                        newStatus = FlagType.UnlockedOnline;
                        break;
                    default:
                        continue;
                        newStatus = FlagType.Locked;
                        break;
                }

                bool changed = achievement.LockType != newStatus;

                if (changed)
                    achievement.LockType = newStatus;

                if (newStatus == FlagType.UnlockedOnline &&
                    item.DateAchieved != DateTime.MinValue &&
                    achievement.UnlockTime != item.DateAchieved)
                {
                    achievement.UnlockTime = item.DateAchieved;
                    changed = true;
                }

                if (changed && !achievement.Update())
                {
                    _appViewModel.ProfileIsModified = true;
                    return false;
                }
            }

            return true;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if(_appViewModel.CurrentGameGPD == null || _appViewModel.CurrentFileEntry == null || _appViewModel.XboxProfileData == null)
            {
                MessageBox.Show("No game selected. Please select a game from the Game List first.", "Achievements", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AchievementsGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            AchievementsGrid.CommitEdit(DataGridEditingUnit.Row, true);

            if (!SaveGPD_Buffer())
            {
                MessageBox.Show("Impossible de mettre à jour le GPD.");
                return;
            }

            //var gameStream = .GetStream();
            //gameStream.Position = 0;

            if (!_appViewModel.CurrentFileEntry.ReplaceGPD(_appViewModel.CurrentGameGPD))
            {
                MessageBox.Show("Impossible de remplacer le GPD dans le package.");
                return;
            }

            _appViewModel.ProfileIsModified = true;

            if (!_appViewModel.XboxProfileData.UserGPD.UpdateTitle(_appViewModel.CurrentGameGPD))
            {
                MessageBox.Show("Impossible de mettre à jour les données du profil.");
                return;
            }

            if(!_appViewModel.XboxProfileData.SaveDashMemory())
            {
                MessageBox.Show("Impossible de sauvegarder le Dash GPD.");
                return;
            }
            //SaveGPD_Buffer();

            //_appViewModel.CurrentFileEntry.Replace(_appViewModel.CurrentGameGPD.GetStream());
            //_appViewModel.XboxProfileData.UserGPD.UpdateTitle(_appViewModel.CurrentGameGPD);
            //_appViewModel.XboxProfileData.SaveDash();

            var userGpd = _appViewModel.XboxProfileData.UserGPD;
            var title = userGpd.TitlesPlayed.FirstOrDefault(t => t.TitleID == _appViewModel.CurrentGameGPD.TitleID);

            if (title != null)
            {
                Debug.WriteLine(
                    $"Jeu : {title.Title} | Succès : {title.EarnedCount}/{title.PossibleCount} | " +
                    $"Gamerscore : {title.EarnedWorth}/{title.PossibleWorth}");
            }

            Debug.WriteLine(
                $"Total du profil : {userGpd.CalculateGamerScoreTotal()}G | " +
                $"Succès : {userGpd.CalculateAchievementsTotal()}");

            IniListAchievements();
        }
    }
}
