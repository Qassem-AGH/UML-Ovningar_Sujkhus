namespace UML_Ovningar_Sujkhus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapa sjukhus
            Hospital hospital = new Hospital
            {
                HospitalName = "Göteborgs Sjukhus",
                HospitalAddress = "Södra Vägen 12"
            };

            // Skapa avdelning
            Department cardiology = new Department 
            { 
                DepartmentName = "Kardiologi" 
            };

            hospital.AddDepartment(cardiology);

            // Lägg till personal
            Doctor doctor = new Doctor
            {
                DoctorID = "D001",
                DoctorName = "Sara"            

            };

            Nurse nurse = new Nurse 
            { 
                NurseID = "N001",
                NurseName = "Suha"
            };

            cardiology.AddStaff(doctor);
            cardiology.AddStaff(nurse);

            // Skapa patient och journal
            Patient patient = new Patient 
            { 
                PatientName = "Mohammad Ali",
                PersonNumber = "850101-1234" 
            };

            Journal journal = new Journal();
            cardiology.WritePatient(patient, journal);

            // Lägg till diagnos och behandling
            doctor.SetDiagnosis(journal, "Hjärtsvikt");
            nurse.PerformTreatment(journal, "Medicinsk behandling och vila");

            // Visa journal
            Console.WriteLine($"Patient: {patient.PatientName}");
            patient.ShowJournal();
        }

    }
}

