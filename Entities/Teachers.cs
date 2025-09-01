using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EF_Home_Work_Four.Entities
{
    internal class Teachers
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }
        public int Id_Dep { get; set; }
        [ForeignKey("Id_Dep")]
        public Departments Departments { get; set; }
    }
}
