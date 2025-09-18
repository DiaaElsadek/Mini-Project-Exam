using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProjectExam.Models;
using MiniProjectExam.Enums;

namespace MiniProjectExam.Contracts
{
    public interface IStudent
    {
        string Name { get; set; }
        string Id { get; set; }
        void OnExamNotification(Subject subject, ExamMode mode);
    }
}
