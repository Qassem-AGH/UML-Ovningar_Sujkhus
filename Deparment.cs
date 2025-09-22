using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace UML_Ovningar_Sujkhus
{
    public class Department : Hospital
    {
        public string DepartmentName;
        public List<Doctor> Doctors = new List<Doctor>();
        public List<Nurse> Nurses = new List<Nurse>();

        public void AddStaff(object staff)
        {
            if (staff is Doctor doctor) Doctors.Add(doctor);
            else if (staff is Nurse nurse) Nurses.Add(nurse);
        }

        public void WritePatient(Patient patient, Journal journal)
        {
            patient.Journal = journal;
        }
    }

}
