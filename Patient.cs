using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Ovningar_Sujkhus
{
    public class Patient
    {
        public string PatientName; 
        public string PersonNumber; 
        public Journal Journal;

        public void ShowJournal()
        {
            Console.WriteLine($"Diagnosis: {Journal?.Diagnosis}, Treatment: {Journal?.Treatment}");
        }
    }

}
