namespace RegistrationSystem
{
    public class CourseRegistration
    {
        public Course Course { get; set; }

        public int Score { get; set; }

        public string Grade { get; set; }

        public CourseRegistration(Course course, int score)
        {
            Course = course;
            Score = score;
            Grade = CalculateGrade(score);
        }

        private static string CalculateGrade(int score)
        {
            if (score >= 70)
            {
                return "A";
            } 

            if (score >= 60) 
            {
                return "B";
            }

            if (score >= 50)
            {
                return "C";
            }
            
            if (score >= 45) 
            {
                return "D";
            }

            if (score >= 40) 
            {
                return "E";
            }

            return "F";
        }
    }
}
