
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using _31241027476_NgoMyChau.Validation;

namespace _31241027476_NgoMyChau.Models;

public class Movie
{
    public int ID { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; }

    public string Summary { get; set; }

    [CheckDateGreaterThanToday]
    public DateTime ReleaseDate { get; set; }

    public string Genre { get; set; }

    [Genre]
    public int GenreID { get; set; }

    public virtual Genre GenreObj { get; set; }

    [Range(5000, 1000000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(1, 5)]
    public int Rated { get; set; }

    public string PicturePath { get; set; }

    [NotMapped]
    public IFormFile PictureUpload { get; set; }
}
