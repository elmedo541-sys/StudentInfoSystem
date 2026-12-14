using System;

namespace StudentInfoSystem
{
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime Birthdate { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }

        public int CourseID { get; set; }
        public int YearLevel { get; set; }
        public string Section { get; set; }
        public string SchoolYear { get; set; }
        public string Semester { get; set; }
        public string Status { get; set; }

        public string FullName
        {
            get { return LastName + ", " + FirstName + " " + MiddleName; }
        }

        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - Birthdate.Year;
                if (Birthdate.Date > DateTime.Today.AddYears(-age))
                    age--;
                return age;
            }
        }
    }
}
