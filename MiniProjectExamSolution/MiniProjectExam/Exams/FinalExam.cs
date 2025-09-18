using MiniProjectExam.Contracts;
using MiniProjectExam.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProjectExam.Models;

namespace MiniProjectExam.Exams
{
    public class FinalExam : BaseExam
    {
        public FinalExam() : base() { }

        public FinalExam(int timeInMinutes) : base(timeInMinutes) { }

        public FinalExam(int timeInMinutes, Subject subject) : base(timeInMinutes, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== FINAL EXAM ===");
            Console.WriteLine($"Subject: {Subject.Name}");
            Console.WriteLine($"Time Limit: {TimeInMinutes} minutes");
            Console.WriteLine($"Total Questions: {NumberOfQuestions}");
            Console.WriteLine($"Mode: {Mode}");
            Console.WriteLine();
            Console.WriteLine("Note: Answers will not be shown after completion.");
            Console.WriteLine();

            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine($"Question {i + 1}:");
                Console.WriteLine(Questions[i].Display());
                Console.WriteLine();
            }

            if (Mode == ExamMode.Finished)
            {
                Console.WriteLine("=== EXAM COMPLETED ===");
                Console.WriteLine("Thank you for completing the final exam.");
                Console.WriteLine("Results will be available after grading.");
            }
        }
    }
}
