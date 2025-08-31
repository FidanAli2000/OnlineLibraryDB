using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace OnlineLibraryDB.Entities;

public class Book
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(10)]
    public string Name { get; set; }
  
    public int Pages { get; set; }
    public int YearPress { get; set; }
    public int Quantity { get; set; }
    [NotMapped]
    public string Comment { get; set; }

    [ForeignKey("Theme")]
    public int Id_Themes { get; set; }

    [ForeignKey("Author")]
    public int Id_Author { get; set; }

    [ForeignKey("Press")]
    public int Id_Press { get; set; }

    [ForeignKey("Category")]
    public int Id_Category { get; set; }


    public List<T_Card> T_Cards { get; set; }
    public List<S_Card> S_Cards { get; set; }
}
