using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Copy
    {
        public int id { get; set; }

        public int book_id { get; set; }

        [ForeignKey("book_id")]
        public Book? Book { get; set; }
    }
}