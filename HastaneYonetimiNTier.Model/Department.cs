using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HastaneYonetimiNTier.Model
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
    }
}
