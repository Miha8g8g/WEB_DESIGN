

namespace WebApp.Models
{
    public class Book
    {
        public int Id { get; set; }

        public int GenreId { get; set; }

        public int AuthorId { get; set; }

        public string Name { get; set; }

        public int Year { get; set; }

        public int Pages { get; set; }

        public string Publisher { get; set; }

        public decimal Price { get; set; }

        public Genre Genre { get; set; }

        public Author Author { get; set; }
    }
}
