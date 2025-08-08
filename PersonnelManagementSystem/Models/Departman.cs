using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonnelManagementSystem.Models
{
    [Table("DEPARTMAN", Schema = "HPRKST55")]
    public class Departman
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        [Column("AD")]
        public string Ad { get; set; }
    }
}
