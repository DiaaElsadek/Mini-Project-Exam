using MiniProjectExam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Questions
{
    public class ChooseOneQuestion : BaseQuestion
    {
        public ChooseOneQuestion() : base() { }

        public ChooseOneQuestion(string body) : base(body) { }

        public ChooseOneQuestion(string header, string body, int marks) : base(header, body, marks) { }

        public override string Display()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Multiple Choice Question (Choose One) - {Header}");
            sb.AppendLine($"Question: {Body}");
            sb.AppendLine("Options:");

            for (int i = 0; i < Answers.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Answers[i].Text}");
            }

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
