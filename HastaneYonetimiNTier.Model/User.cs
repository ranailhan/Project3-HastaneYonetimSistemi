using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HastaneYonetimiNTier.Model
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)] // Kullanıcı adı max 50 karakter
        public string Username { get; set; }

        [Required]
        [StringLength(255)] // Şifreler hash'lendiğinde uzayacağı için 255 idealdir
        public string Password { get; set; }

        [Required]
        [StringLength(20)] // Admin, Doctor, Patient, Secretary vb.
        public string Role { get; set; }
    }
}

