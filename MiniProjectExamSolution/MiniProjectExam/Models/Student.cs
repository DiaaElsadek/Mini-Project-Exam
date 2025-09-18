using MiniProjectExam.Contracts;
using MiniProjectExam.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public class Student : IStudent
    {
        public string Name { get; set; }
        public string Id { get; set; }

        public Student() : this(string.Empty, string.Empty) { }

        public Student(string name) : this(name, Guid.NewGuid().ToString()) { }

        public Student(string name, string id)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Id = id ?? throw new ArgumentNullException(nameof(id));
        }

        public void OnExamNotification(Subject subject, ExamMode mode)
        {
            Console.WriteLine($"Notification for {Name}: {subject.Name} exam is now {mode}");
        }

        public override string ToString()
        {
            return $"{Name} (ID: {Id})";
        }
    }
}
