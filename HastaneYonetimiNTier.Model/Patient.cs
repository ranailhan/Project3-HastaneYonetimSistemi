using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HastaneYonetimiNTier.Model
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Ad")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Soyad")]
        public string LastName { get; set; }

        [Required]
        [DisplayName("Doğum Tarihi")]
        public DateTime DateOfBirth { get; set; }

        [StringLength(10)]
        [DisplayName("Cinsiyet")]
        public string Gender { get; set; }

        [Required]
        [StringLength(15)]
        [DisplayName("Telefon Numarası")]
        public string PhoneNumber { get; set; }

        [StringLength(100)] // YENİ: nvarchar(max) olmasını engellemek için sınır koyduk
        [DisplayName("E-Posta")]
        public string Email { get; set; }

        [StringLength(500)]
        [DisplayName("Adres")]
        public string Address { get; set; }

        [Required]
        [StringLength(11, MinimumLength = 11)] // YENİ: TC Kimlik numarasının tam 11 hane olmasını zorunlu kıldık
        [DisplayName("TC Kimlik No")]
        public string IdentityNumber { get; set; }

        [DisplayName("Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now; // YENİ: Varsayılan olarak bugünün tarihini atar

        [DisplayName("Aktif Mi?")]
        public bool IsActive { get; set; } = true; // YENİ: Varsayılan olarak aktif başlar

        // Bire-Bir User İlişkisi
        public int UserId { get; set; }

        [ForeignKey("UserId")] // YENİ: Veritabanı ilişkisini kesinleştirdik
        public User User { get; set; }
    }
}
