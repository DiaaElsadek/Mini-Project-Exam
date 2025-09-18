using MiniProjectExam.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public class AnswerList : List<IAnswer>, ICloneable
    {
        private readonly string _logFileName;

        public AnswerList() : this($"AnswerList_{Guid.NewGuid():N}.log") { }

        public AnswerList(string logFileName) : base()
        {
            _logFileName = logFileName ?? throw new ArgumentNullException(nameof(logFileName));
        }

        public new void Add(IAnswer answer)
        {
            if (answer == null) throw new ArgumentNullException(nameof(answer));

            base.Add(answer);
            LogAnswer(answer);
        }

        private void LogAnswer(IAnswer answer)
        {
            try
            {
                using var writer = new StreamWriter(_logFileName, append: true);
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Answer: {answer}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log answer: {ex.Message}");
            }
        }

        public object Clone()
        {
            var clonedList = new AnswerList(_logFileName);
            foreach (var answer in this)
            {
                clonedList.Add((IAnswer)answer.Clone());
            }
            return clonedList;
        }

        public List<IAnswer> GetCorrectAnswers()
        {
            return this.Where(a => a.IsCorrect).ToList();
        }
    }
}
