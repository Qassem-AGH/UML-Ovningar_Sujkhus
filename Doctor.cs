namespace UML_Ovningar_Sujkhus
{
    public class Doctor
    {
        public string DoctorID;
        public string DoctorName;

        public void SetDiagnosis(Journal journal, string diagnosis)
        {
            journal.Diagnosis = diagnosis;
        }
    }

}
