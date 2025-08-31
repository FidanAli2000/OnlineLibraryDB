using System.ComponentModel.DataAnnotations;

namespace OnlineLibraryDB.Entities
{
    public class Faculty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Name { get; set; }

        public List<Group> Groups { get; set; }
    }
}
