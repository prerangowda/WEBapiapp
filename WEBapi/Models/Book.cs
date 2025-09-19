namespace WebApplication1.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Isbn { get; set; } = string.Empty;

        public string BookName { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;
    }
}
