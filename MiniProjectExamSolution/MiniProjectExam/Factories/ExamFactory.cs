using MiniProjectExam.Exams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProjectExam.Models;

namespace MiniProjectExam.Factories
{
    public static class ExamFactory
    {
        public static BaseExam CreateExam(string examType, int timeInMinutes, Subject subject)
        {
            return examType.ToLower() switch
            {
                "practice" => new PracticeExam(timeInMinutes, subject),
                "final" => new FinalExam(timeInMinutes, subject),
                _ => throw new ArgumentException($"Unknown exam type: {examType}")
            };
        }
    }
}
