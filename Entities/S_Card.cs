using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibraryDB.Entities;

public class S_Card
{
    [Key]
    public int Id { get; set; }

    [Required]                      
    [DataType(DataType.Date)]       
    public DateTime DateOut { get; set; }

    [NotMapped]
    public DateTime? DateIn { get; set; }

    [ForeignKey("Student")]
    public int Id_Student { get; set; }
    public Student Student { get; set; }

    [ForeignKey("Book")]
    public int Id_Book { get; set; }
    public Book Book { get; set; }

    [ForeignKey("Lib")]
    public int Id_Lib { get; set; }
    public Lib Lib { get; set; }
}
