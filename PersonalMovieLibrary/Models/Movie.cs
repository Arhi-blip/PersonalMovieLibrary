using System;
using System.Collections.Generic;
using System.Text;


namespace PersonalMovieLibrary.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Year { get; set; }
        public string Genre { get; set; } = "";
        public string Director { get; set; } = "";
        public int Rating { get; set; }
        public bool Status { get; set; }
    }
}


