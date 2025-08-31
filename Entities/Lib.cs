using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities;

public class Lib
{
    [Key]
    public int Id { get; set; }
    [Required]
    [StringLength(10)]
    public string FirstName { get; set; }

    [Required]
    [StringLength(20)]
    public string LastName { get; set; }

    public List<T_Card> T_Cards { get; set; }
    public List<S_Card> S_Cards { get; set; }
}
