using MiniProjectExam.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public class QuestionList : List<IQuestion>, ICloneable
    {
        private readonly string _logFileName;

        public QuestionList() : this($"QuestionList_{Guid.NewGuid():N}.log") { }

        public QuestionList(string logFileName) : base()
        {
            _logFileName = logFileName ?? throw new ArgumentNullException(nameof(logFileName));
        }

        public new void Add(IQuestion question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));

            base.Add(question);
            LogQuestion(question);
        }

        private void LogQuestion(IQuestion question)
        {
            try
            {
                using var writer = new StreamWriter(_logFileName, append: true);
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Question: {question}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log question: {ex.Message}");
            }
        }

        public object Clone()
        {
            var clonedList = new QuestionList(_logFileName);
            foreach (var question in this)
            {
                clonedList.Add((IQuestion)question.Clone());
            }
            return clonedList;
        }
    }
}
