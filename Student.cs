

namespace RegistrationSystem
{
    public class Student
    {
        public string Name { get; set; } //Name of Student
        public int Id { get; set; } //Id number of Student
        public string Department { get; set;} // Department of Student from Enumerable Area
        public List<CourseRegistration> Registrations { get; set; } //List of courses student is offering
        public List<Course> Courses { get; set; } //List of courses student is offering
        public double Gpa { get; set; } //GPA of Student
        


        public Student(string name, int id, string department, List<CourseRegistration> registrations, List<Course> courses, double gpa) //Student constructor for creating student objects
        {
            Name = name;
            Id = id;
            Department = department;
            Registrations = registrations;
            Courses = courses;
            Gpa = gpa;
        }

        public void DisplayProfile()
        {
            Console.WriteLine($"Student Name: {Name}");
            Console.WriteLine($"Student Id Number: {Id}");
            Console.WriteLine($"Student Department: {Department}");
            Console.WriteLine($"Number of Courses Offering: {Registrations.Count}");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Courses Offering:");
            int n = 1;
            foreach (var course in Courses)
            {
                Console.WriteLine($"{n}. {course.CourseName} ({course.CourseCode})  {course.Units} Units");
                n++;
            }

        }
    }
}