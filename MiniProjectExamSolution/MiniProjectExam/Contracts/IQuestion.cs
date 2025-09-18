using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniProjectExam.Models;

namespace MiniProjectExam.Contracts
{
    public interface IQuestion : ICloneable, IComparable<IQuestion>
    {
        string Header { get; set; }
        string Body { get; set; }
        int Marks { get; set; }
        AnswerList Answers { get; set; }
        string Display();
        bool ValidateAnswer(AnswerList studentAnswers);
    }
}
