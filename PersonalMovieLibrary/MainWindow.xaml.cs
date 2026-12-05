using System.Windows;
using PersonalMovieLibrary.ViewModels;
using PersonalMovieLibrary.Data;

namespace PersonalMovieLibrary
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DatabaseService database = new DatabaseService(); // объект класса DatabaseService для работы с базой данных
            database.InitializeDatabase(); // вызов метода InitializeDatabase() для инициализации базы данных
            database.SeedMoviesIfEmpty();

            DataContext = new MainViewModel();

        }
        private void AddToLibrary_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel viewModel)
            {
                viewModel.AddSelectedMovieToLibrary();
            }
        }
    }
}
