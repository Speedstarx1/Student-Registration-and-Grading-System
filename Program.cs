

namespace RegistrationSystem
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var scienceCourseList = new List<Course>(); //List of courses for Science students only
            var artsCourseList = new List<Course>(); //List of courses for Arts students only
            var commercialCourseList = new List<Course>(); //List of courses for Commercial students only

            //All possible Courses for students in the school
            var Course1 = new Course(" General Mathematics", "MAT101", 3);
            var Course2 = new Course("English Language", "ENG101", 3);
            var Course3 = new Course("Physics", "PHY101", 3);
            var Course4 = new Course("Chemistry", "CHM101", 3);
            var Course5 = new Course("Biology", "BIO101", 3);
            var Course6 = new Course("Computer Science", "CSC101", 3);
            var Course7 = new Course("Social Studies", "SOC101", 2);
            var Course8 = new Course("Geography", "GEO101", 3);
            var Course9 = new Course("Entrepreneurship", "ENT101", 3);
            var Course10 = new Course("Philosophy", "PHY01", 2);
            var Course11 = new Course("Literature", "LIT101", 2);
            var Course12 = new Course("Yoruba", "YOR101", 2);
            var Course13 = new Course("Business Studies", "BUS101", 3);
            var Course14 = new Course("History", "HIS101", 2);
            var Course15 = new Course("Accounting", "ACC101", 3);
            var Course16 = new Course("Economics", "ECO101", 3);


            //Courses for Science students
            scienceCourseList.Add(Course1);
            scienceCourseList.Add(Course2);
            scienceCourseList.Add(Course3);
            scienceCourseList.Add(Course4);
            scienceCourseList.Add(Course5);
            scienceCourseList.Add(Course6);
            scienceCourseList.Add(Course8);

            //Courses for Arts Students
            artsCourseList.Add(Course1);
            artsCourseList.Add(Course2);
            artsCourseList.Add(Course10);
            artsCourseList.Add(Course11);
            artsCourseList.Add(Course12);
            artsCourseList.Add(Course14);

            //Courses for Commercial Students
            commercialCourseList.Add(Course1);
            commercialCourseList.Add(Course2);
            commercialCourseList.Add(Course7);
            commercialCourseList.Add(Course9);
            commercialCourseList.Add(Course13);
            commercialCourseList.Add(Course15);
            commercialCourseList.Add(Course16);

            var johnStudent1 = new List<CourseRegistration>
            {
                new CourseRegistration(Course1, 85),
                new CourseRegistration(Course2, 72),
                new CourseRegistration(Course3, 90),
                new CourseRegistration(Course4, 60),
                new CourseRegistration(Course5, 40),
                new CourseRegistration(Course6, 59),
                new CourseRegistration(Course8, 70)
            };

            var janeStudent2 = new List<CourseRegistration>
            {
                new CourseRegistration(Course1, 78),
                new CourseRegistration(Course2, 82),
                new CourseRegistration(Course10, 88),
                new CourseRegistration(Course11, 65),
                new CourseRegistration(Course12, 55),
                new CourseRegistration(Course14, 72)
            };

            var michaelStudent3 = new List<CourseRegistration>
            {
                new CourseRegistration(Course1, 80),
                new CourseRegistration(Course2, 75),
                new CourseRegistration(Course7, 68),
                new CourseRegistration(Course9, 59),
                new CourseRegistration(Course13, 85),
                new CourseRegistration(Course15, 70),
                new CourseRegistration(Course16, 35)
            };

            var emilyStudent4 = new List<CourseRegistration>
            {
                new CourseRegistration(Course1, 88),
                new CourseRegistration(Course2, 60),
                new CourseRegistration(Course3, 95),
                new CourseRegistration(Course4, 75),
                new CourseRegistration(Course5, 85),
                new CourseRegistration(Course6, 67),
                new CourseRegistration(Course8, 58)
            };



            //create list of students
            var listofstudents = new List<Student>();

            //Creating student objects (sample space: 4 Students)
            var Student1 = new Student("John Doe", 12345, "Science", johnStudent1, scienceCourseList, 4.2);
            var Student2 = new Student("Jane Smith", 67890, "Arts", janeStudent2, artsCourseList, 3.8);
            var Student3 = new Student("Michael Johnson", 54321, "Commercial", michaelStudent3, commercialCourseList, 3.5);
            var Student4 = new Student("Emily Davis", 98765, "Science", emilyStudent4, scienceCourseList, 4.0);
            
            //assign student objects in list
            listofstudents.Add(Student1);
            listofstudents.Add(Student2); 
            listofstudents.Add(Student3); 
            listofstudents.Add(Student4); 
            
            //Each Student with courses and scores
            
            

           

            
            Admin.DisplayAllStudents(listofstudents);

            Admin.DisplayStudentProfile(Student1);

            Admin.DisplayResult(Student3);


        }



    
        
       

        
    }

}