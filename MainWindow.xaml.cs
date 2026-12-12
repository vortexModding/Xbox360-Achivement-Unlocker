using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Xbox360_Achivement_Unlocker.Pages;

namespace Xbox360_Achivement_Unlocker
{
    public partial class MainWindow : Window
    {
        private readonly AppViewModel _appViewModel = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Affiche Home au premier lancement.
            PageContent.Content = new HomePage(_appViewModel);
        }

        private bool CheckBeforeShowPage ()
        {
            if (!_appViewModel.ProfileIsLoaded)
            {
                MessageBox.Show("Please load a profile first.", "Game List", MessageBoxButton.OK, MessageBoxImage.Warning);

                HomeNav.IsChecked = true;
                PageContent.Content = new HomePage(_appViewModel);
                return false; // arrête le traitement du clic
            }
            return true;
        }

        private void Navigation_Click(object sender, RoutedEventArgs e)
        {
            RadioButton nav = (RadioButton)sender;

            switch (nav.Tag as string)
            {
                case "Home":
                    { 
                        PageContent.Content = new HomePage(_appViewModel);
                    }
                    break;

                case "GameList":
                    {
                        if (!CheckBeforeShowPage() || _appViewModel.XboxProfileData == null)
                            return;

                        if (!_appViewModel.GamePageIsIni)
                        {
                            _appViewModel.ProfileGamesList = _appViewModel.GetGamesFromProfile(_appViewModel.XboxProfileData);
                            _appViewModel.GamePageIsIni = true;
                        }

                        PageContent.Content = new GameListPage(_appViewModel);
                    }
                    break;

                case "Achievement":
                    {
                        if (!CheckBeforeShowPage() || _appViewModel.XboxProfileData == null)
                            return;

                        if (_appViewModel.titlePlayedSelected != null)
                        {
                            _appViewModel.ProfileGamesList = _appViewModel.GetGamesFromProfile(_appViewModel.XboxProfileData);
                            _appViewModel.GamePageIsIni = true;
                        }
                        else
                        {
                            MessageBox.Show("Please Select a Game first.", "Game List", MessageBoxButton.OK, MessageBoxImage.Warning);
                            ProfileNav.IsChecked = true;
                            //HomeNav.IsChecked = true;
                            PageContent.Content = new GameListPage(_appViewModel);
                        }
                        PageContent.Content = new AchievementPage(_appViewModel);
                    }
                    break;

                case "Save":
                    if (!CheckBeforeShowPage())
                        return;

                    PageContent.Content = new SavePage(_appViewModel);
                    break;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Évite de déplacer la fenêtre quand on clique sur le bouton Power.
            if (e.ButtonState == MouseButtonState.Pressed &&
                e.OriginalSource is DependencyObject source &&
                FindVisualParent<Button>(source) is null)
            {
                DragMove();
            }
        }

        private static T? FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject? parent = VisualTreeHelper.GetParent(child);
            while (parent is not null)
            {
                if (parent is T target)
                    return target;

                parent = VisualTreeHelper.GetParent(parent);
            }

            return null;
        }

        private void ProfileNav_Checked(object sender, RoutedEventArgs e)
        {

            
        }
    }
}
