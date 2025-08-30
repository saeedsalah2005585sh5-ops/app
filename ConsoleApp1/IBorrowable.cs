using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal interface IBorrowable
    {
        void BorrowBook(Book book);
        void ReturnBook(Book book, int daysLate);  
    }
}
