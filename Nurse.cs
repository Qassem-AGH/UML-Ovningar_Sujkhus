using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Ovningar_Sujkhus
{
    public class Nurse 
    {
        public string NurseID;
        public string NurseName;

        public void PerformTreatment(Journal journal, string treatment)
        {
            journal.Treatment = treatment;
        }
    }

}
