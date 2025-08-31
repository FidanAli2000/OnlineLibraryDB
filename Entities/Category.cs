using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities;

public class Category
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(20)]
    public string Name { get; set; }

    public List<Book> Books { get; set; }
}
