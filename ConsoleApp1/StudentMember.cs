using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class StudentMember : Member , IBorrowable
    {
        private Book BorrowedBook;
        


        public StudentMember(Book BorrowBook, string name, int memberId, string title, string author) : base(name, memberId,title,author)
        {
            BorrowedBook = null;
           
        }

        


        public void ReturnBook(Book book,int daysLate) { 

            
                book.Return();
                BorrowedBook = null;
                double fee = CalcuLateFee(daysLate);
            Console.WriteLine($"{name} returned '{book.Gettitle}' {daysLate} days late.Penalty : {fee} JOD .");

            
        }

        void IBorrowable.BorrowBook(Book book)
        {
            throw new NotImplementedException();
        }
        public override double CalcuLateFee(int dayslate)
        {
            return dayslate * 0.5;
        }

        public void BorrowBook(Book book) {
            BorrowedBook = book;
            book.Borrow();
            Console.WriteLine($"student , '{name}' borrowed '{book.Gettitle}'.");
        
        
        }

        
    }
    


}
