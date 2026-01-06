namespace WebApplication1.DTOs
{
    public class BookReadDto
    {
        public int id { get; set; }
        public string title { get; set; }
        public int year { get; set; }
        public AuthorDto Author { get; set; }
    }
}
