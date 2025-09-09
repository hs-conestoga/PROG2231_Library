namespace Library.Models
{
    public static class BookRepository
    {
        public static List<Book> Books =
        [
            new Book { Title = "Pride and Prejudice", Author = "Jane Austen", Year = "1813", Genre = Genre.Fiction },
            new Book { Title = "Dune", Author = "Frank Herbert", Year = "1965", Genre = Genre.SciFi },
            new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Year = "2011", Genre = Genre.NonFiction },
            new Book { Title = "The Hound of the Baskervilles", Author = "Arthur Conan Doyle", Year = "1902", Genre = Genre.Mystery }
        ];
    }
}

