


namespace DelegatesExercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>(); // list of students in the system

            while (true)
            {
                Console.WriteLine("Welcome to the grading system");

                Console.WriteLine("Please inter your name: or enter 'done' when finished");

                string studentName = Console.ReadLine();

                if (studentName == "done")
                {
                    break;
                }

                List<int> studentGrades = new List<int>(); // list of grades for a specific student

                Console.WriteLine("Please inter your grades: (5 subjects) ");

                for (int i = 0; i < 5; i++)
                {
                    int gradeValue =int.Parse(Console.ReadLine());

                    studentGrades.Add(gradeValue);
                }
                Student student = new Student();
                student.Name = studentName;
                student.Grades = studentGrades;
                students.Add(student);

                Console.WriteLine($"A new student added to the system with name {student.Name} with total {student.Grades.Count}");
            }

            GradingSystem gradingSystem = new GradingSystem();

            gradingSystem.DisplaygGradinginfo(students,CalculateAvgType01,
                (double x) =>
                {
                    if (x >= 15)
                    {
                        return true;
                    }
                    return false;
                },
                (Student student, double Average, bool isPassed) => Console.WriteLine($"New student name {student.Name} is passing status is {isPassed}"));
        }
        private static void DisplayData(Student student, double average, bool isPassed)
        {
            string status = "Passed";

            if (!isPassed)
            {
                status = "Failed";
            }
            Console.WriteLine($"The user name is {student.Name} and average grade is {average}");
            Console.WriteLine($"The user name is {student.Name} and status is {status}");
        }

        private static double CalculateAvgType01(List<int> grades)
        {
            return grades.Sum()/grades.Count();
        }

        private static bool checkIfStudentPassed(double averageValue)
        {
            if (averageValue >= 30)
            {
                return true;
            }
                return false;
        }
        private static bool checkIfStudentPassed02(double averageValue)
        {
            if (averageValue >= 20)
            {
                return true;
            }
            return false;
        }


    }
}
