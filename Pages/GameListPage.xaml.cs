using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using X360.Profile;

namespace Xbox360_Achivement_Unlocker.Pages
{
    public partial class GameListPage : UserControl
    {
        private readonly AppViewModel _appViewModel;
        private ObservableCollection<GameEntry> _games = new();
        private ICollectionView? _gamesView;

        
        //private readonly string _dataFilePath;
        public GameListPage(AppViewModel appViewModel)
        {
            InitializeComponent();

            _appViewModel = appViewModel;
        }

        private void GameListPage_Loaded(object sender, RoutedEventArgs e)
        {
            

            _games = UpdateGamesList();
            _gamesView = CollectionViewSource.GetDefaultView(_games);
            _gamesView.Filter = FilterGame;

            // Set ItemsSource directly so the page does not overwrite a shared DataContext.
            GamesGrid.ItemsSource = _gamesView;
            
            UpdateGameCount();
        }

        private void GameListPage_Unloaded(object sender, RoutedEventArgs e)
        {
            // L'utilisateur quitte la page
        }

        private ObservableCollection<GameEntry> UpdateGamesList()
        {
            if(_appViewModel.XboxProfileData == null || _appViewModel.XboxProfileData.UserGPD == null)
                return new ObservableCollection<GameEntry>();

            ObservableCollection < GameEntry > Entry = new ObservableCollection<GameEntry>();
            foreach (var item in _appViewModel.XboxProfileData.UserGPD.TitlesPlayed)
            {
                Entry.Add(new GameEntry { 
                    GameName = item.Title,
                    Gamerscore = item.EarnedWorth.ToString() + " of " + item.PossibleWorth.ToString(),
                    Achievements = item.EarnedCount.ToString() + " of " + item.PossibleCount.ToString(),
                    LastPlayed = item.LastLoadedDT
                });
            }

            // Sort the games by LastPlayed in descending order
            Entry = new ObservableCollection<GameEntry>(Entry.OrderByDescending(g => g.LastPlayed));

            return Entry;
        }

        private bool FilterGame(object item)
        {
            if (item is not GameEntry game)
                return false;

            string search = SearchBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(search))
                return true;

            return game.GameName.Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _gamesView?.Refresh();
            UpdateGameCount();
        }

        private void GamesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GamesGrid.SelectedItem is not GameEntry game || _appViewModel.XboxProfileData == null || _appViewModel.XboxProfileData.UserGPD == null)
            {
                MessageBox.Show("No game selected or profile data is not loaded. Please select(or re-select) a game from the Game List.", "Game List", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // La ligne choisie est disponible dans game
            TitlePlayedEntry? titlePlayedSelected = _appViewModel.XboxProfileData.UserGPD.TitlesPlayed.FirstOrDefault(t => t.Title == game.GameName);
            if (titlePlayedSelected == null)
            {
                MessageBox.Show("Selected game not found in profile data.", "Game List", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _appViewModel.titlePlayedSelected = titlePlayedSelected;
        }
        private void UpdateGameCount()
        {
            if (_gamesView == null || GameCountText == null)
                return;

            int count = _gamesView.Cast<object>().Count();
            GameCountText.Text = count == 1 ? "1 game" : $"{count} games";
        }

        private void SetNow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is GameEntry game)
                game.LastPlayed = DateTime.Now;
        }

        private void SaveDates_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GamesGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                GamesGrid.CommitEdit(DataGridEditingUnit.Row, true);

                if (_appViewModel.XboxProfileData == null)
                    throw new InvalidOperationException("No profile data is loaded.");

                bool updated = false;
                foreach (GameEntry game in _games)
                {
                    if (!game.LastPlayed.HasValue)
                        continue;

                    TitlePlayedEntry? entry = _appViewModel.XboxProfileData.UserGPD.TitlesPlayed
                        .FirstOrDefault(title => title.Title == game.GameName);

                    if (entry == null)
                        continue;

                    entry.LastLoadedDT = game.LastPlayed.Value;
                    if (entry.Update())
                        updated = true;
                }

                if (!updated)
                    throw new InvalidOperationException("No game dates could be updated.");

                if (!_appViewModel.XboxProfileData.SaveDashMemory())
                    throw new InvalidOperationException("The profile data could not be saved.");

                _appViewModel.ProfileIsModified = true;
                StatusText.Text = "Dates saved successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The dates could not be saved.\n\n" + ex.Message,
                    "Game List",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void AddGameProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Work in Progress...", "Comming Soon", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;

            if (_appViewModel.XboxProfileData == null)
            {
                MessageBox.Show("No profile data loaded.", "Add Game", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a Game GPD File",
                Filter = "Game GPD Files (*.gpd)|*.gpd|All Files (*.*)|*.*",
                Multiselect = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            

            bool Modified = false;
            if (openFileDialog.ShowDialog() == true)
            {
                DateTime NewDateTime = new DateTime();
                NewDateTime = DateTime.Now;
                foreach (string file in openFileDialog.FileNames)
                {

                    try
                    {
                        uint ID = Convert.ToUInt32(System.IO.Path.GetFileNameWithoutExtension(file), 16);
                        GameGPD gameGPD = new GameGPD(file, ID);

                        if (_appViewModel.XboxProfileData.AddGame(gameGPD))
                        {
                            Modified = true;
                            if (!_appViewModel.UpdateTitlesPlayed(NewDateTime, ID))
                            {
                                MessageBox.Show(
                                    $"The game was added, but its last-played date could not be saved: {file}",
                                    "Add Game",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                            }

                            Debug.WriteLine($"Added game from file: {file} with ID: {ID}");
                            Debug.WriteLine($"Updated TitlesPlayed for game ID: {ID} with last-played date: {NewDateTime}");
                            NewDateTime = NewDateTime.AddMinutes(1);
                        }
                        else
                        {
                            MessageBox.Show($"Failed to add game from file: {file}. It may already exist in the profile or the profile data is not loaded.", "Add Game", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }

                        gameGPD.Close();

                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading game from file: {file}\n\n{ex.Message}", "Add Game", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }

            if (Modified)
            {
                _games = UpdateGamesList();
                _gamesView = CollectionViewSource.GetDefaultView(_games);
                _gamesView.Filter = FilterGame;
                GamesGrid.ItemsSource = _gamesView;
                UpdateGameCount();
                _appViewModel.ProfileIsModified = true;
            }

        }
    }

    public class GameEntry : INotifyPropertyChanged
    {
        private DateTime? _lastPlayed;

        public string GameName { get; set; } = string.Empty;
        public string Gamerscore { get; set; } = "—";
        public string Achievements { get; set; } = "—";

        public DateTime? LastPlayed
        {
            get => _lastPlayed;
            set
            {
                if (_lastPlayed == value)
                    return;

                _lastPlayed = value;
                OnPropertyChanged(nameof(LastPlayed));
                OnPropertyChanged(nameof(LastPlayedDate));
                OnPropertyChanged(nameof(LastPlayedText));
            }
        }

        public DateTime? LastPlayedDate
        {
            get => LastPlayed?.Date;
            set
            {
                if (value == null)
                {
                    LastPlayed = null;
                    return;
                }

                TimeSpan time = LastPlayed?.TimeOfDay ?? TimeSpan.Zero;
                LastPlayed = value.Value.Date.Add(time);
            }
        }

        public string LastPlayedText
        {
            get => LastPlayed?.ToString("dd/MM/yy HH:mm:ss", CultureInfo.InvariantCulture) ?? "—";
            set
            {
                if (!DateTime.TryParseExact(
                    value,
                    "dd/MM/yy HH:mm:ss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
                {
                    throw new FormatException("Enter the date and time as dd/MM/yy HH:mm:ss.");
                }

                LastPlayed = parsedDate;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
