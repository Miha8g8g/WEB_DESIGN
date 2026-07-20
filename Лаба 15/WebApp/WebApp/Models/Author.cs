

namespace WebApp.Models
{
    public class Author
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string MiddleName { get; set; }

        public string About { get; set; }

        public string PhotoPath { get; set; }

        public IEnumerable<Book> Books { get; set; }


    }
}
