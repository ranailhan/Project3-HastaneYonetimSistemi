using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HastaneYonetimiNTier.Model
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Ad")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Soyad")]
        public string LastName { get; set; }

        [StringLength(15)]
        [DisplayName("Telefon Numarası")]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(100)] // E-posta için sınır koymak iyidir
        [DisplayName("E-Posta")]
        public string Email { get; set; }

        [DisplayName("Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Varsayılan değer verdik

        [DisplayName("Aktif Mi?")]
        public bool IsActive { get; set; } = true;

        // Bire-Bir User İlişkisi
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        // Çoka-Bir Department İlişkisi (YENİ EKLENDİ)
        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
    }
}
