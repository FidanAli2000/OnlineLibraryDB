using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities;

public class Press
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Name { get; set; }

    public List<Book> Books { get; set; }
}
