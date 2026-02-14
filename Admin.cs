
namespace RegistrationSystem
{
    public class Admin
    {
        public static void DisplayStudentProfile(Student student)
        {
            student.DisplayProfile();
        }

        public static void DisplayAllStudents(List<Student> students)
        {   int n = 1;
            Console.WriteLine("List of Students: ");
            foreach (var student in students)
            {
                Console.WriteLine($"{n}. Name: {student.Name}\nId Number: {student.Id}\nDepartment: {student.Department} Department\n");
                Console.WriteLine("-------------------------------\n");
                n++;
            }
        }

        public static void DisplayResult(Student student)
        {
            Console.WriteLine($"Student Name: {student.Name}");
            Console.WriteLine($"Student Id Number: {student.Id}");
            Console.WriteLine($"Student Department: {student.Department}");
            Console.WriteLine($"Number of Courses Offering: {student.Courses.Count}");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Results:");
            int n = 1;
            foreach (var reg in student.Registrations)
            {
                Console.WriteLine($"{n}. {reg.Course.CourseName} - Score: {reg.Score} Grade: {reg.Grade}");
                n++;
            }
            Console.WriteLine($"GPA: {student.Gpa}");

        }
    }
}
