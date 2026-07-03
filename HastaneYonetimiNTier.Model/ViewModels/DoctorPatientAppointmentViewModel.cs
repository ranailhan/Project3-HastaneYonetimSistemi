using System;
using System.Collections.Generic;
using System.Text;

namespace HastaneYonetimiNTier.Model.ViewModels
{
    public class DoctorPatientAppointmentViewModel
    {
        public string PatientName { get; set; }
        public string Notes { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string DoctorName { get; set; }
        public AppointmentStatus Status { get; set; }

        
    }
}
