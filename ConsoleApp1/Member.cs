using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal abstract class Member : Book
    {
        protected string name;
        protected int memberId;

       

        public Member(string name, int memberId, string title, string author  ):base ( title,  author)
        {
            this.name = name;
            this.memberId = memberId;
        }

        public abstract double CalcuLateFee(int daysLate);
    }
}
