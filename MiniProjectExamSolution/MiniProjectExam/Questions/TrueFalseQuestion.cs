using MiniProjectExam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Questions
{
    public class TrueFalseQuestion : BaseQuestion
    {
        public TrueFalseQuestion() : base()
        {
            InitializeAnswers();
        }

        public TrueFalseQuestion(string body) : base(body)
        {
            InitializeAnswers();
        }

        public TrueFalseQuestion(string header, string body, int marks) : base(header, body, marks)
        {
            InitializeAnswers();
        }

        private void InitializeAnswers()
        {
            if (Answers.Count == 0)
            {
                Answers.Add(new Answer("True", false));
                Answers.Add(new Answer("False", false));
            }
        }

        public override string Display()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"True/False Question - {Header}");
            sb.AppendLine($"Question: {Body}");
            sb.AppendLine("Options:");
            sb.AppendLine("1. True");
            sb.AppendLine("2. False");
            sb.AppendLine($"Marks: {Marks}");
            return sb.ToString();
        }

        public override bool ValidateAnswer(AnswerList studentAnswers)
        {
            if (studentAnswers == null || studentAnswers.Count != 1)
                return false;

            var correctAnswer = Answers.GetCorrectAnswers().FirstOrDefault();
            var studentAnswer = studentAnswers.FirstOrDefault();

            return correctAnswer != null && studentAnswer != null &&
                   correctAnswer.Text.Equals(studentAnswer.Text, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
