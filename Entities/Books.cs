using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EF_Home_Work_Four.Entities
{
    internal class Books
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        public int Pages { get; set; }
        [Required]
        public int YearPress { get; set; }
        public int Id_Themes { get; set; }
        [ForeignKey("Id_Themes")]
        public Themes Themes { get; set; }
        public int Id_Category { get; set; }
        [ForeignKey("Id_Category")]
        public Categories Categories { get; set; }
        public int Id_Author { get; set; }
        [ForeignKey("Id_Author")]
        public Authors Authors { get; set; }
        public int Id_Press { get; set; }
        [ForeignKey("Id_Press")]
        public Press Press { get; set; }
        [Required]
        [MaxLength(100)]
        public string Comment { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
