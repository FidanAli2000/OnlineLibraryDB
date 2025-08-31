using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineLibraryDB.Entities
{
    public class Group
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(10)]
        public string Name { get; set; }

        [ForeignKey("Faculty")]  
        public int Id_Faculty { get; set; }

        public List<Student> Students { get; set; }
    }
}
