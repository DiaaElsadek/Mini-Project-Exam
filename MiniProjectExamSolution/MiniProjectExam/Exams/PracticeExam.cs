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
    public class PracticeExam : BaseExam
    {
        public PracticeExam() : base() { }

        public PracticeExam(int timeInMinutes) : base(timeInMinutes) { }

        public PracticeExam(int timeInMinutes, Subject subject) : base(timeInMinutes, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== PRACTICE EXAM ===");
            Console.WriteLine($"Subject: {Subject.Name}");
            Console.WriteLine($"Time Limit: {TimeInMinutes} minutes");
            Console.WriteLine($"Total Questions: {NumberOfQuestions}");
            Console.WriteLine($"Mode: {Mode}");
            Console.WriteLine();

            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine($"Question {i + 1}:");
                Console.WriteLine(Questions[i].Display());
                Console.WriteLine();
            }

            if (Mode == ExamMode.Finished)
            {
                ShowAnswers();
            }
        }

        private void ShowAnswers()
        {
            Console.WriteLine("=== CORRECT ANSWERS ===");

            for (int i = 0; i < Questions.Count; i++)
            {
                var question = Questions[i];
                var correctAnswers = question.Answers.GetCorrectAnswers();

                Console.WriteLine($"Question {i + 1} - Correct Answer(s):");
                foreach (var answer in correctAnswers)
                {
                    Console.WriteLine($"  • {answer.Text}");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Your Score: {CalculateScore()} / {Questions.Sum(q => q.Marks)}");
        }
    }
}
