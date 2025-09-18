using MiniProjectExam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Questions
{
    public class ChooseAllQuestion : BaseQuestion
    {
        public ChooseAllQuestion() : base() { }

        public ChooseAllQuestion(string body) : base(body) { }

        public ChooseAllQuestion(string header, string body, int marks) : base(header, body, marks) { }

        public override string Display()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Multiple Choice Question (Choose All That Apply) - {Header}");
            sb.AppendLine($"Question: {Body}");
            sb.AppendLine("Options (select all that apply):");

            for (int i = 0; i < Answers.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Answers[i].Text}");
            }

            sb.AppendLine($"Marks: {Marks}");
            return sb.ToString();
        }

        public override bool ValidateAnswer(AnswerList studentAnswers)
        {
            if (studentAnswers == null)
                return false;

            var correctAnswers = Answers.GetCorrectAnswers();

            if (correctAnswers.Count != studentAnswers.Count)
                return false;

            return correctAnswers.All(correct =>
                studentAnswers.Any(student =>
                    correct.Text.Equals(student.Text, System.StringComparison.OrdinalIgnoreCase)));
        }
    }
}
