using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class TeacherMember : Member, IBorrowable
    {
        public Book BorrwedBook;
       

        public TeacherMember(string name, int memberId, string title, string author) : base(name, memberId,title,author)
        {
            BorrwedBook = null;
        }

        public void ReturnBook(Book book,int daysLate)
        {
            BorrwedBook = book;
            book.Return();
            double fee = CalcuLateFee(daysLate);
            Console.WriteLine($"{name} returned '{book.Gettitle}' {daysLate} days late.Penalty : {fee} JOD .");
        }
        public override double CalcuLateFee(int dayslate)
        {
            return dayslate * 0.2;
        }

        public void BorrowBook(Book book)
        {
            throw new NotImplementedException();
        }


    }
}
