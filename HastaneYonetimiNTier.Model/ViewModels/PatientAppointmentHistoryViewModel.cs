using System;
using System.Collections.Generic;
using System.Text;

namespace HastaneYonetimiNTier.Model.ViewModels
{
    public class PatientAppointmentHistoryViewModel
    {
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; }
        public string Notes { get; set; }
    }
}
