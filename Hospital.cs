namespace UML_Ovningar_Sujkhus
{
    public class Hospital
    {
        public string HospitalName;
        public string HospitalAddress;
        public List<Department> Departments = new List<Department>();

        public void AddDepartment(Department department)
        {
            Departments.Add(department);
        }
    }

}
