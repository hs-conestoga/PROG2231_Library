namespace Library.Models
{
    public enum Genre { Fiction, NonFiction, SciFi, Mystery }

    public class Book
    {
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required string Year { get; set; }
        public required Genre Genre { get; set; }
    }
}

