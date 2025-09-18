using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Contracts
{
    public interface IAnswer : ICloneable, IComparable<IAnswer>
    {
        string Text { get; set; }
        bool IsCorrect { get; set; }
    }
}
