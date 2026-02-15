using System.ComponentModel.DataAnnotations;

namespace MIDTERM_A4_BSIT32E1_RAQUEM_LORENZO.Data
{
    public class Quote
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}

