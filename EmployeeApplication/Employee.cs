namespace EmployeeNamespace
{
    public class Employee
    {
        private string _employeeId;
        private string _firstName;
        private string _lastName;
        private string _position;

        public string EmployeeId
        {
            get { return this._employeeId; }
            set { this._employeeId = value; }
        }

        public string FirstName
        {
            get { return this._firstName; }
            set { this._firstName = value; }
        }

        public string LastName
        {
            get { return this._lastName; }
            set { this._lastName = value; }
        }

        public string Position
        {
            get { return this._position; }
            set { this._position = value; }
        }

        public Employee()
        {
            this._employeeId = string.Empty;
            this._firstName = string.Empty;
            this._lastName = string.Empty;
            this._position = string.Empty;
        }

        public Employee(string employeeId, string firstName, string lastName, string position)
        {
            this._employeeId = employeeId;
            this._firstName = firstName;
            this._lastName = lastName;
            this._position = position;
        }
    }
}