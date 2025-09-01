using System.ComponentModel.DataAnnotations;
namespace EF_Home_Work_Four.Entities
{
    internal class Departments
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
    }
}
