using System.ComponentModel.DataAnnotations;

namespace BookManager.DTOs
{
    public class CreateUpdateBookDto
    {
        [Required, StringLength(200)] public string Title { get; set; } = string.Empty;
        [Required, StringLength(200)] public string Author { get; set; } = string.Empty;
        [Required, StringLength(50)]  public string ISBN { get; set; } = string.Empty;
        [Required] public DateTime PublishedDate { get; set; }
        [Range(0, 100000)] public decimal Price { get; set; }
        [StringLength(100)] public string Genre { get; set; } = string.Empty;
        [Range(0, 100000)] public int Stock { get; set; }
    }
}