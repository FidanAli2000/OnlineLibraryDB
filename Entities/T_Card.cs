using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibraryDB.Entities;

public class T_Card
{
    [Key]
    public int Id { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOut { get; set; }
    [Required]
    public DateTime? DateIn { get; set; }


    [ForeignKey("Teacher")]
    public int Id_Teacher { get; set; }
    public Teacher Teacher { get; set; }

    [ForeignKey("Book")]
    public int Id_Book { get; set; }
    public Book Book { get; set; }

    [ForeignKey("Lib")]
    public int Id_Lib { get; set; }
    public Lib Lib { get; set; }
}
