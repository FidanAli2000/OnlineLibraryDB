using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities;

public class Author
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string FirstName { get; set; }
    [Required]
    [StringLength(20)]
    public string LastName { get; set; }

    public List<Book> Books { get; set; }
}
