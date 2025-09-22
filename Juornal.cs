using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML_Ovningar_Sujkhus
{
    public class Journal
    {
        public string Diagnosis;
        public string Treatment;

        public void AddInfo(string diagnosis, string treatment)
        {
            Diagnosis = diagnosis;
            Treatment = treatment;
        }
    }

}
