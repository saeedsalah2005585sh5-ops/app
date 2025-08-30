using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Book
    {
        private string title;
        private string author;
        private bool isBorrowed;

        public Book(string title, string author )
        {
            this.title = title;
            this.author = author;
            this.isBorrowed = false;
            Console.WriteLine($"Book ,'{title}' by '{author}' created.");
        }
        
        public string Gettitle() 
        {
            return this.title;
        }

        public void Borrow()
        {
            this.isBorrowed = true;
        }
        public void Return()
        {
            this.isBorrowed = false;
        }
       
    }
}
