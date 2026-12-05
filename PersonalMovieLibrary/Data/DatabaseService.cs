using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using Microsoft.Data.Sqlite;
using PersonalMovieLibrary.Models;
using System.Collections.Generic;

namespace PersonalMovieLibrary.Data
{
    public class DatabaseService
    {
        private readonly string _connectionString =
    "Data Source=movies.db";
    

    public void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString)) //подключение к базе данных
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                CREATE TABLE IF NOT EXISTS Movies (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Year INTEGER NOT NULL,
                    Genre TEXT NOT NULL,
                    Director TEXT NOT NULL,
                    Rating INTEGER NOT NULL,
                    Status BOOLEAN NOT NULL
                );
            ";
                command.ExecuteNonQuery();
                var iibraryCommand = connection.CreateCommand();
                iibraryCommand.CommandText =
                @"
                CREATE TABLE IF NOT EXISTS MyLibrary (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovieId INTEGER NOT NULL UNIQUE,
                    Rating  INTEGER NOT NULL DEFAULT 0,
                    Starus INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (MovieId) REFERENCES Movies(Id)
                );
            ";
                iibraryCommand.ExecuteNonQuery();
            }
        }
    public void AddMovie(Movie movie)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
    INSERT INTO Movies (Name, Year, Genre, Director, Rating, Status)
    VALUES ($name, $year, $genre, $director, $rating, $status);"; //поля для таблицы Movies, которые будут заполняться значениями из объекта movie и указываем значения, которые нужно вставить
            //указываем значения, которые нужно вставить в таблицу Movies
            command.Parameters.AddWithValue("$name", movie.Name); 
            command.Parameters.AddWithValue("$year", movie.Year);
            command.Parameters.AddWithValue("$genre", movie.Genre);
            command.Parameters.AddWithValue("$director", movie.Director);
            command.Parameters.AddWithValue("$rating", movie.Rating);
            command.Parameters.AddWithValue("$status", movie.Status);

            command.ExecuteNonQuery();
        }
        public List<Movie> GetMovies()
        {
            List<Movie> movies = new List<Movie>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText =
                "SELECT Id, Name, Year, Genre, Director FROM Movies;";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
               Movie movie = new Movie
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Year = reader.GetInt32(2),
                    Genre = reader.GetString(3),
                    Director = reader.GetString(4)              
                };

                movies.Add(movie);
            }

            return movies;
        }

        public void SeedMoviesIfEmpty()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Movies;"; // считает сколько фильмов уже есть в базе данных
            long count = (long)command.ExecuteScalar(); // возвращает количество фильмов в базе данных
            if (count == 0) // проверяет, если количество фильмов равно нулю, то добавляет фильмы в базу данных
                            // используем метод AddMovie для добавления фильмов в базу данных
            {
                AddMovie(new Movie { Name = "Начало", Year = 2010, Genre = "Фантастика", Director = "Кристофер Нолан" });
                AddMovie(new Movie { Name = "Темный рыцарь", Year = 2008, Genre = "Боевик", Director = "Кристофер Нолан" });
                AddMovie(new Movie { Name = "Интерстеллар", Year = 2014, Genre = "Фантастика", Director = "Кристофер Нолан" });
                AddMovie(new Movie { Name = "Матрица", Year = 1999, Genre = "Фантастика", Director = "Лана и Лилли Вачовски" });
                AddMovie(new Movie { Name = "Властелин колец: Братство кольца", Year = 2001, Genre = "Фэнтези", Director = "Питер Джексон" });
            }
        }

        public void AddToMyLibrary(int MovieId)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT OR IGNORE INTO MyLibrary (MovieId)
                VALUES ($movieId);
            ";

            command.Parameters.AddWithValue("$movieID", MovieId);
            command.ExecuteNonQuery();
        }
        public void updert(int MovieId)
        {

        }

    }

}
