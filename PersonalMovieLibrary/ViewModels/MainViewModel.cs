using PersonalMovieLibrary.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using PersonalMovieLibrary.Data;
using System.Linq;


namespace PersonalMovieLibrary.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<Movie> Movies { get; set; }
        public Movie SelectedMovie { get; set; }

        public MainViewModel()
        {
            DatabaseService database = new DatabaseService();

            Movies = new ObservableCollection<Movie>(
                database.GetMovies());

            SelectedMovie = Movies.FirstOrDefault();
        }
        public void AddSelectedMovieToLibrary()
        {
            if (SelectedMovie == null)
            {
                return;
            }
            DatabaseService database = new DatabaseService();
            database.AddToMyLibrary(SelectedMovie.Id);
        }
    }
}


