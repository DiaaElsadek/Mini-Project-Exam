using MiniProjectExam.Contracts;
using MiniProjectExam.Enums;
using MiniProjectExam.Exams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public delegate void ExamNotificationHandler(object sender, ExamNotificationEventArgs e);

    public abstract class BaseExam : ICloneable, IComparable<BaseExam>
    {
        public int TimeInMinutes { get; set; }
        public int NumberOfQuestions => Questions.Count;
        public QuestionList Questions { get; set; }
        public Dictionary<IQuestion, AnswerList> QuestionAnswerDictionary { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; private set; }

        public event ExamNotificationHandler ExamModeChanged;

        protected BaseExam() : this(60, new Subject()) { }

        protected BaseExam(int timeInMinutes) : this(timeInMinutes, new Subject()) { }

        protected BaseExam(int timeInMinutes, Subject subject)
        {
            TimeInMinutes = timeInMinutes < 0 ? 60 : timeInMinutes;
            Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            Questions = new QuestionList();
            QuestionAnswerDictionary = new Dictionary<IQuestion, AnswerList>();
            Mode = ExamMode.Starting;
        }

        public void SetMode(ExamMode mode)
        {
            if (Mode != mode)
            {
                Mode = mode;
                OnExamModeChanged(new ExamNotificationEventArgs(Subject, Mode));
            }
        }

        protected virtual void OnExamModeChanged(ExamNotificationEventArgs e)
        {
            ExamModeChanged?.Invoke(this, e);
        }

        public abstract void ShowExam();

        public virtual void AddQuestion(IQuestion question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));

            Questions.Add(question);
            QuestionAnswerDictionary[question] = new AnswerList();
        }

        public virtual int CalculateScore()
        {
            return QuestionAnswerDictionary.Sum(kvp =>
                kvp.Key.ValidateAnswer(kvp.Value) ? kvp.Key.Marks : 0);
        }

        public virtual object Clone()
        {
            var cloned = (BaseExam)MemberwiseClone();
            cloned.Questions = (QuestionList)Questions.Clone();
            cloned.QuestionAnswerDictionary = new Dictionary<IQuestion, AnswerList>();

            foreach (var kvp in QuestionAnswerDictionary)
            {
                cloned.QuestionAnswerDictionary[kvp.Key] = (AnswerList)kvp.Value.Clone();
            }

            cloned.Subject = (Subject)Subject.Clone();
            return cloned;
        }

        public int CompareTo(BaseExam other)
        {
            if (other == null) return 1;
            return Subject.CompareTo(other.Subject);
        }

        public override string ToString()
        {
            return $"{Subject.Name} Exam - {NumberOfQuestions} questions, {TimeInMinutes} minutes";
        }

        public override bool Equals(object obj)
        {
            if (obj is BaseExam other)
            {
                return Subject.Equals(other.Subject) && TimeInMinutes == other.TimeInMinutes;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Subject, TimeInMinutes);
        }
    }
}
