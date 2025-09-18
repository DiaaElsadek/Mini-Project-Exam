using MiniProjectExam.Contracts;
using MiniProjectExam.Enums;
using MiniProjectExam.Exams;
using MiniProjectExam.Models;
using MiniProjectExam.Questions;
using System;
using System.Collections.Generic;

namespace MiniProjectExam
{
    internal class Program
    {
        private static List<IStudent> students = new List<IStudent>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== EXAMINATION SYSTEM ===");

            // Initialize students
            InitializeStudents();

            // Create subjects
            var mathSubject = new Subject("Mathematics", "MATH101", "Basic Mathematics", 3);
            var csSubject = new Subject("Computer Science", "CS101", "Introduction to Programming", 4);

            // Create exams
            var practiceExam = new PracticeExam(60, mathSubject);
            var finalExam = new FinalExam(120, csSubject);

            // Subscribe students to exam notifications
            SubscribeStudentsToExams(practiceExam, finalExam);

            // Add sample questions
            SetupSampleQuestions(practiceExam, finalExam);

            // User interaction
            while (true)
            {
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Take Practice Exam");
                Console.WriteLine("2. Take Final Exam");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice (1-3): ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TakeExam(practiceExam);
                        break;
                    case "2":
                        TakeExam(finalExam);
                        break;
                    case "3":
                        Console.WriteLine("Thank you for using the Examination System!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private static void InitializeStudents()
        {
            students.Add(new Student("Alice Johnson", "S001"));
            students.Add(new Student("Bob Smith", "S002"));
            students.Add(new Student("Carol Davis", "S003"));
        }

        private static void SubscribeStudentsToExams(params BaseExam[] exams)
        {
            foreach (var exam in exams)
            {
                exam.ExamModeChanged += OnExamModeChanged;
            }
        }

        private static void OnExamModeChanged(object sender, ExamNotificationEventArgs e)
        {
            foreach (var student in students)
            {
                student.OnExamNotification(e.Subject, e.Mode);
            }
        }

        private static void SetupSampleQuestions(BaseExam practiceExam, BaseExam finalExam)
        {
            // Practice Exam Questions
            var tfQuestion = new TrueFalseQuestion("Basic Math", "2 + 2 = 4", 5);
            tfQuestion.Answers[0].IsCorrect = true; // True is correct

            var mcqQuestion = new ChooseOneQuestion("Algebra", "What is the value of x in: 2x + 4 = 10?", 10);
            mcqQuestion.Answers.Add(new Answer("x = 2", false));
            mcqQuestion.Answers.Add(new Answer("x = 3", true));
            mcqQuestion.Answers.Add(new Answer("x = 4", false));

            practiceExam.AddQuestion(tfQuestion);
            practiceExam.AddQuestion(mcqQuestion);

            // Final Exam Questions
            var multiSelectQuestion = new ChooseAllQuestion("Programming", "Which of the following are programming languages?", 15);
            multiSelectQuestion.Answers.Add(new Answer("C#", true));
            multiSelectQuestion.Answers.Add(new Answer("HTML", false));
            multiSelectQuestion.Answers.Add(new Answer("Python", true));
            multiSelectQuestion.Answers.Add(new Answer("CSS", false));

            var csQuestion = new TrueFalseQuestion("OOP", "Inheritance is a principle of Object-Oriented Programming", 5);
            csQuestion.Answers[0].IsCorrect = true; // True is correct

            finalExam.AddQuestion(multiSelectQuestion);
            finalExam.AddQuestion(csQuestion);
        }

        private static void TakeExam(BaseExam exam)
        {
            Console.Clear();

            // Set exam to starting mode
            exam.SetMode(ExamMode.Starting);

            Console.WriteLine("Press any key to start the exam...");
            Console.ReadKey();

            // Set exam to queued mode
            exam.SetMode(ExamMode.Queued);

            // Show the exam
            exam.ShowExam();

            // Simulate taking the exam
            Console.WriteLine("\nPress any key to finish the exam...");
            Console.ReadKey();

            // Set exam to finished mode
            exam.SetMode(ExamMode.Finished);

            // Show exam results (behavior differs between practice and final)
            exam.ShowExam();

            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey();
            Console.Clear();
        }
    }

}
