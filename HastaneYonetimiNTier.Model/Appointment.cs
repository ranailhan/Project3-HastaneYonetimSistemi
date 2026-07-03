using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HastaneYonetimiNTier.Model
{
    public class Appointment
    {

        [Key]
        public int AppointmentId { get; set; }

        // Doktor İlişkisi (Senin örneğindeki DepartmanNo gibi)
        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public Doctor Doctor { get; set; }

        // Hasta İlişkisi
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

        [Required]
        [DisplayName("Randevu Tarihi")]
        public DateTime AppointmentDate { get; set; }

        [DisplayName("Süre (Dakika)")]
        public int Duration { get; set; }

        [StringLength(500)]
        [DisplayName("Randevu Notları")]
        public string? Notes { get; set; }

        [DisplayName("Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; }

        [DisplayName("Güncellenme Tarihi")]
        public DateTime? UpdatedDate { get; set; }
        [DisplayName("Randevu Durumu")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending; // Varsayılan olarak Pending başlasın

       
    }
}

