namespace BkInvAppCore.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set;  }
        public required string Author { get; set; }
        public string? Genre { get; set; }
        public required DateTime PublicationDate { get; set; }
        public string? ISBN { get; set; }
    }
}
