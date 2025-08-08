using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonnelManagementSystem.Models
{
    [Table("KULLANICI", Schema = "HPRKST55")]
    public class Kullanici
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        [Column("KULLANICI_ADI")]
        public string KullaniciAdi { get; set; }

        [Required]
        [Column("SIFRE")]
        public string Sifre { get; set; }
       
        


        [Required]
        [Column("ROL")]
        public string Yetki { get; set; }

    }
    public class ReCaptchaResponse
    {
        public bool success { get; set; }
        public DateTime challenge_ts { get; set; }
        public string hostname { get; set; }
    }

}
