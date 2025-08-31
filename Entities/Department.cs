using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities;

public class Department
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(30)]
    public string Name { get; set; }

    public List<Teacher> Teachers { get; set; }
}
