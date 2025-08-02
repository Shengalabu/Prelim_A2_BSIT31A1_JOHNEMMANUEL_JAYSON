using System;

namespace Prelim_A1_BSIT31A1_johnemmenuel_jayson_activity2.Models
{
    public class Book
    {
        public string Title { get; set; }

        public Author Author { get; set; }

        public DateTime? LastBorrowed { get; set; }

        public DateTime? LastReturned { get; set; }

        public Genre BookGenre { get; set; } 
    }

    public enum Genre
    {
        Fiction,
        NonFiction,
        Mystery,
        Romance,
        Thriller,
        Fantasy,
        ScienceFiction,
        Historical,
        Biography,
        Poetry,
        Classic
    }
}
