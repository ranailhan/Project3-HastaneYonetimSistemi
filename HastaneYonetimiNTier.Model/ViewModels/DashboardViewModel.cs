using System;
using System.Collections.Generic;
using System.Text;

namespace HastaneYonetimiNTier.Model.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalDepartment { get; set; }
        public int TotalDoctor { get; set; }
        public int TotalPatient { get; set; }
        public int TotalAppointment { get; set; }

        public int TodaysAppointmentCount { get; set; }
        public int PendingAppointmentCount { get; set; }
        public int ConfirmedAppointmentCount { get; set; }
        public int CancelledAppointmentCount { get; set; }

        public List<DepartmentAppointmentViewModel> DepartmentAppointments { get; set; }
        public List<DoctorPatientAppointmentViewModel> DoctorPatientAppointment { get; set; }
        public List<PatientAppointmentHistoryViewModel> PatientAppointmentHistory { get; set; }
        public List<DepartmentDoctorViewModel> DepartmentDoctor { get; set; }
        public List<DoctorAppointmentCountViewModel> DoctorAppointmentCount { get; set; }

    }
}
