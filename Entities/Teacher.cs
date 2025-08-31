using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibraryDB.Entities;

public class Teacher
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(10)]
    public string FirstName { get; set; }
    [Required]
    [StringLength(20)]
    public string LastName { get; set; }


    [ForeignKey("Department")]  
    public int Id_Dep { get; set; }

    public Department Department { get; set; } 

    public List<T_Card> T_Cards { get; set; }
}
