using MiniProjectExam.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProjectExam.Models;

namespace MiniProjectExam.Exams
{
    public class ExamNotificationEventArgs : EventArgs
    {
        public Subject Subject { get; }
        public ExamMode Mode { get; }

        public ExamNotificationEventArgs(Subject subject, ExamMode mode)
        {
            Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            Mode = mode;
        }
    }
}
