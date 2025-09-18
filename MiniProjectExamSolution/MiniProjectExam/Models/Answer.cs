using MiniProjectExam.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public class Answer : IAnswer
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answer() : this(string.Empty, false) { }

        public Answer(string text) : this(text, false) { }

        public Answer(string text, bool isCorrect)
        {
            Text = text ?? throw new ArgumentNullException(nameof(text));
            IsCorrect = isCorrect;
        }

        public object Clone()
        {
            return new Answer(Text, IsCorrect);
        }

        public int CompareTo(IAnswer other)
        {
            if (other == null) return 1;
            return string.Compare(Text, other.Text, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Text} ({(IsCorrect ? "Correct" : "Incorrect")})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Answer other)
            {
                return Text == other.Text && IsCorrect == other.IsCorrect;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Text, IsCorrect);
        }
    }
}
