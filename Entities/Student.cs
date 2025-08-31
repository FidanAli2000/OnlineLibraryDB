using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace OnlineLibraryDB.Entities;

public class Student
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(10)]
    public string FirstName { get; set; }
    [Required]
    [StringLength(20)]
    public string LastName { get; set; }

    [NotMapped]
    public int Term { get; set; }

    [ForeignKey("Group")]  
    public int Id_Group { get; set; }

    public List<S_Card> S_Cards { get; set; }
}
