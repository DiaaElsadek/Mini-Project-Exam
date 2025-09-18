using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProjectExam.Models
{
    public class Subject : ICloneable, IComparable<Subject>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int CreditHours { get; set; }

        public Subject() : this(string.Empty, string.Empty) { }

        public Subject(string name) : this(name, string.Empty) { }

        public Subject(string name, string code) : this(name, code, string.Empty, 3) { }

        public Subject(string name, string code, string description, int creditHours)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Code = code ?? string.Empty;
            Description = description ?? string.Empty;
            CreditHours = creditHours < 0 ? 0 : creditHours;
        }

        public object Clone()
        {
            return new Subject(Name, Code, Description, CreditHours);
        }

        public int CompareTo(Subject other)
        {
            if (other == null) return 1;
            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Code}: {Name}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Subject other)
            {
                return Name == other.Name && Code == other.Code;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Code);
        }
    }
}
