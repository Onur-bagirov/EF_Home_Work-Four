using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EF_Home_Work_Four.Entities
{
    internal class Groups
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public int Id_Faculty { get; set; }
        [ForeignKey("Id_Faculty ")]
        public Faculties Faculties { get; set; }
    }
}
