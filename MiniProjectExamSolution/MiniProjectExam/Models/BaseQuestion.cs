using MiniProjectExam.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public abstract class BaseQuestion : IQuestion
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }

        protected BaseQuestion() : this(string.Empty, string.Empty, 0) { }

        protected BaseQuestion(string body) : this(string.Empty, body, 1) { }

        protected BaseQuestion(string header, string body, int marks)
        {
            Header = header ?? string.Empty;
            Body = body ?? throw new ArgumentNullException(nameof(body));
            Marks = marks < 0 ? 0 : marks;
            Answers = new AnswerList();
        }

        public abstract string Display();
        public abstract bool ValidateAnswer(AnswerList studentAnswers);

        public virtual object Clone()
        {
            var cloned = (BaseQuestion)MemberwiseClone();
            cloned.Answers = (AnswerList)Answers.Clone();
            return cloned;
        }

        public int CompareTo(IQuestion other)
        {
            if (other == null) return 1;
            return string.Compare(Body, other.Body, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Header}: {Body} ({Marks} marks)";
        }

        public override bool Equals(object obj)
        {
            if (obj is BaseQuestion other)
            {
                return Header == other.Header && Body == other.Body && Marks == other.Marks;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Header, Body, Marks);
        }
    }
}
