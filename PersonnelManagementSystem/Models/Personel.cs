using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonnelManagementSystem.Models
{
    [Table("PERSONEL", Schema = "HPRKST55")]
    public class Personel
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Ad zorunludur")]
        [Column("AD")]
        public string? Ad { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur")]
        [Column("SOYAD")]
        public string? Soyad { get; set; }

        [Column("DOGUM_TARIHI")]    
        public DateTime? DogumTarihi { get; set; }

        [Required]
        [Column("CINSIYET")]
        public string? Cinsiyet { get; set; }

        [Column("YAS")]
        public int? Yas { get; set; }

        [Column("AKTIF")]
        public int? Aktif { get; set; }

        [Required]
        [Column("TELEFON")]
        public string? Telefon { get; set; }

        [Column("EPOSTA")]
        public string? Eposta { get; set; }

        [Column("POZISYON_ID")]
        [Display(Name = "POZISYON_ID")]
        public int PozisyonId { get; set; }

        [ForeignKey("PozisyonId")]
        public Pozisyon? Pozisyon { get; set; }
    }
}
