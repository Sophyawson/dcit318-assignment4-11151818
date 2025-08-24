using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public static class SimpleDatabase
    {
        private static List<Doctor> doctors = new List<Doctor>();
        private static List<Patient> patients = new List<Patient>();
        private static List<Appointment> appointments = new List<Appointment>();
        private static int nextDoctorId = 1;
        private static int nextPatientId = 1;
        private static int nextAppointmentId = 1;

        public static void InitializeSampleData()
        {
            if (doctors.Count == 0)
            {
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Samantha Aikins", Specialization = "Neurology", IsAvailable = true });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Stephanie Gyekye", Specialization = "Orthopedics", IsAvailable = true });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Henry Tackie", Specialization = "Oncology", IsAvailable = false });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Princess Burland", Specialization = "Gynecology", IsAvailable = true });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Sophia Kissi", Specialization = "Psychiatry", IsAvailable = true });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Esther Boadiwaa", Specialization = "ENT", IsAvailable = false });
                doctors.Add(new Doctor { DoctorID = nextDoctorId++, Name = "Dr. Lordina Asante", Specialization = "Radiology", IsAvailable = true });
            }

            if (patients.Count == 0)
            {
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Yaa Kwakye", Email = "yaa.kwakye@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Selim Fiagome", Email = "selim.fiagome@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Esther Tetteh", Email = "esther.tetteh@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Kodwo Annan", Email = "kodwo.annan@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Marian Otiwah", Email = "marian.otiwah@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Augustina Bugyei", Email = "augustina.bugyei@example.com" });
                patients.Add(new Patient { PatientID = nextPatientId++, Name = "Sophia Yawson", Email = "sophia.yawson@example.com" });
            }
        }

        public static DataTable GetAllDoctors()
        {
            var dt = new DataTable();
            dt.Columns.Add("DoctorID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Specialization", typeof(string));
            dt.Columns.Add("IsAvailable", typeof(bool));

            foreach (var doctor in doctors.OrderBy(d => d.Name))
            {
                dt.Rows.Add(doctor.DoctorID, doctor.Name, doctor.Specialization, doctor.IsAvailable);
            }

            return dt;
        }

        public static DataTable GetAvailableDoctors()
        {
            var dt = new DataTable();
            dt.Columns.Add("DoctorID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Specialization", typeof(string));

            var availableDoctors = doctors.Where(d => d.IsAvailable).OrderBy(d => d.Name);
            foreach (var doctor in availableDoctors)
            {
                dt.Rows.Add(doctor.DoctorID, doctor.Name, doctor.Specialization);
            }

            return dt;
        }

        public static DataTable GetAllPatients()
        {
            var dt = new DataTable();
            dt.Columns.Add("PatientID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Email", typeof(string));

            foreach (var patient in patients.OrderBy(p => p.Name))
            {
                dt.Rows.Add(patient.PatientID, patient.Name, patient.Email);
            }

            return dt;
        }

        public static DataTable GetAllAppointments()
        {
            var dt = new DataTable();
            dt.Columns.Add("AppointmentID", typeof(int));
            dt.Columns.Add("PatientName", typeof(string));
            dt.Columns.Add("DoctorName", typeof(string));
            dt.Columns.Add("AppointmentDate", typeof(DateTime));
            dt.Columns.Add("AppointmentTime", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            foreach (var appointment in appointments.OrderByDescending(a => a.AppointmentDate))
            {
                var patient = patients.FirstOrDefault(p => p.PatientID == appointment.PatientID);
                var doctor = doctors.FirstOrDefault(d => d.DoctorID == appointment.DoctorID);
                
                dt.Rows.Add(
                    appointment.AppointmentID,
                    patient?.Name ?? "Unknown",
                    doctor?.Name ?? "Unknown",
                    appointment.AppointmentDate,
                    appointment.AppointmentTime,
                    appointment.Status
                );
            }

            return dt;
        }

        public static bool AddAppointment(int patientId, int doctorId, DateTime appointmentDate, string appointmentTime)
        {
            try
            {
                // Check if doctor is available
                var doctor = doctors.FirstOrDefault(d => d.DoctorID == doctorId);
                if (doctor == null || !doctor.IsAvailable)
                {
                    return false;
                }

                // Check if time slot is available
                var existingAppointment = appointments.FirstOrDefault(a => 
                    a.DoctorID == doctorId && 
                    a.AppointmentDate.Date == appointmentDate.Date && 
                    a.AppointmentTime == appointmentTime);

                if (existingAppointment != null)
                {
                    return false;
                }

                appointments.Add(new Appointment
                {
                    AppointmentID = nextAppointmentId++,
                    PatientID = patientId,
                    DoctorID = doctorId,
                    AppointmentDate = appointmentDate,
                    AppointmentTime = appointmentTime,
                    Status = "Scheduled"
                });

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool UpdateAppointment(int appointmentId, DateTime appointmentDate, string appointmentTime, string status)
        {
            try
            {
                var appointment = appointments.FirstOrDefault(a => a.AppointmentID == appointmentId);
                if (appointment != null)
                {
                    appointment.AppointmentDate = appointmentDate;
                    appointment.AppointmentTime = appointmentTime;
                    appointment.Status = status;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static bool DeleteAppointment(int appointmentId)
        {
            try
            {
                var appointment = appointments.FirstOrDefault(a => a.AppointmentID == appointmentId);
                if (appointment != null)
                {
                    appointments.Remove(appointment);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static DataTable SearchAppointments(string searchTerm)
        {
            var dt = new DataTable();
            dt.Columns.Add("AppointmentID", typeof(int));
            dt.Columns.Add("PatientName", typeof(string));
            dt.Columns.Add("DoctorName", typeof(string));
            dt.Columns.Add("AppointmentDate", typeof(DateTime));
            dt.Columns.Add("AppointmentTime", typeof(string));
            dt.Columns.Add("Status", typeof(string));

            var results = appointments.Where(a =>
            {
                var patient = patients.FirstOrDefault(p => p.PatientID == a.PatientID);
                var doctor = doctors.FirstOrDefault(d => d.DoctorID == a.DoctorID);
                
                return (patient?.Name?.ToLower().Contains(searchTerm.ToLower()) ?? false) ||
                       (doctor?.Name?.ToLower().Contains(searchTerm.ToLower()) ?? false) ||
                       (doctor?.Specialization?.ToLower().Contains(searchTerm.ToLower()) ?? false);
            }).OrderByDescending(a => a.AppointmentDate);

            foreach (var appointment in results)
            {
                var patient = patients.FirstOrDefault(p => p.PatientID == appointment.PatientID);
                var doctor = doctors.FirstOrDefault(d => d.DoctorID == appointment.DoctorID);
                
                dt.Rows.Add(
                    appointment.AppointmentID,
                    patient?.Name ?? "Unknown",
                    doctor?.Name ?? "Unknown",
                    appointment.AppointmentDate,
                    appointment.AppointmentTime,
                    appointment.Status
                );
            }

            return dt;
        }
    }

    public class Doctor
    {
        public int DoctorID { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class Appointment
    {
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string Status { get; set; }
    }
}

