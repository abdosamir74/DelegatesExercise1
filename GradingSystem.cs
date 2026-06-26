using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatesExercise1
{
    internal class GradingSystem
    {
        public void DisplaygGradinginfo( List<Student> students,
            Func<List<int>,double> calcualteAverage,
            Predicate<double> checkIfPassed,
            Action<Student,double,bool> DisplayData)
        {
            foreach (var student in students)
            {
                foreach (var Grade in student.Grades)
                {
                    double averageGrades = calcualteAverage(student.Grades);
                    bool isStudentPass = checkIfPassed(averageGrades);
                    DisplayData(student, averageGrades, isStudentPass);
                }
            }
        }
    }
}
