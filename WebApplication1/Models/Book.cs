using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Book
    {
        public int id { get; set; }
        public string title { get; set; }
        public int year { get; set; }

        public int author_id { get; set; }
        [ForeignKey("author_id")]
        public Author? Author { get; set; }//// Znak zapytania '?' oznacza, że pole może być puste 

        public ICollection<Copy>? Copies { get; set; } // zbiór kopii książki, musi być.
    }
}
