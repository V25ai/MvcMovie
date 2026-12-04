using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcMovie.Models;
public class Movie
{
    public int Id { get; set; }
    [StringLength(60, MinimumLength = 3,
        ErrorMessage = "Title must be between {2} and {1} characters long.")]
    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Release Date")]
    public DateTime ReleaseDate { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z\s]*$",
        ErrorMessage = "Genre must start with a capital letter and contain only letters and spaces.")]
    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(30, ErrorMessage = "Genre cannot be longer than {1} characters.")]
    public string? Genre { get; set; }

    [Range(1, 100, ErrorMessage = "Price must be between {1} and {2}.")]
    [DataType(DataType.Currency)]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [RegularExpression(@"^[A-Z]+[a-zA-Z0-9""'\s-]*$",
        ErrorMessage = "Rating must start with a capital letter and use only valid rating characters.")]
    [StringLength(5, ErrorMessage = "Rating cannot be longer than {1} characters.")]
    [Required(ErrorMessage = "Rating is required.")]
    public string? Rating { get; set; }
}
