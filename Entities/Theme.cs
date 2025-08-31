using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibraryDB.Entities;

public class Theme
{
    [Key]
    public int Id { get; set; }
    [NotMapped]
    public string Name { get; set; }

    public List<Book> Books { get; set; }
}
