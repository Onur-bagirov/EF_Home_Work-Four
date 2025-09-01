using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EF_Home_Work_Four.Entities
{
    internal class Students
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirtsName { get; set; }
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }
        public int Id_Group { get; set; }
        [ForeignKey("Id_Group")]
        public Groups Groups { get; set; }
        [Required]
        public int Term { get; set; }
    }
}
