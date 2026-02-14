

namespace RegistrationSystem
{
    public class Course
    {
        public string CourseName {get; set;} //Name of course
        public string CourseCode{get; set;} // Course code for course
        public int Units {get; set;} // Number of units for course

        public Course(string courseName, string courseCode, int units) //Course constructor for creating course objects
        {
            CourseName = courseName;
            CourseCode = courseCode;
            Units = units;

        }

        


       
        
    }
}