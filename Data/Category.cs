using System.ComponentModel.DataAnnotations;

namespace MIDTERM_A4_BSIT32E1_CLIMACO_ALEXA.Data;

public class Category
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public List<Quote> Quotes { get; set; } = new();
}
