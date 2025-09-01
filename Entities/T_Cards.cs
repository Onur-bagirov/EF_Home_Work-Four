using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EF_Home_Work_Four.Entities
{
    internal class T_Cards
    {
        [Key]
        public int Id { get; set; }
        public int Id_Teacher { get; set; }
        [ForeignKey("Id_Teacher")]
        public Teachers Teacher { get; set; }
        public int Id_Book { get; set; }
        [ForeignKey("Id_Book")]
        public Books Books { get; set; }
        [Required]
        public int DateOut { get; set; }
        [Required]
        public int DateIn { get; set; }
        public int Id_Lib { get; set; }
        [ForeignKey("Id_Lib")]
        public Libs Libs { get; set; }
    }
}
