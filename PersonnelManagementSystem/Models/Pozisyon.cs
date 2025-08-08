using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonnelManagementSystem.Models
{
    [Table("POZISYON", Schema = "HPRKST55")]
    public class Pozisyon
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        [Column("AD")]
        public string Ad { get; set; }

        [Required]
        [Column("DEPARTMAN_ID")]
        public int DepartmanId { get; set; }

        
        public Departman? Departman { get; set; }

    }
}
