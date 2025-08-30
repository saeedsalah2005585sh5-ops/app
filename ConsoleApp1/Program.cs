using ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        Book b1 = new Book("c","saeed amin");
        Book b2 = new Book("calss","salah saeed");

        StudentMember s1 = new StudentMember(b1,"saeed", 100,"usa","jone");
        StudentMember t2 = new StudentMember(b2,"ahmed",201,"jo","sara");
        s1.BorrowBook(b1);
        s1.ReturnBook(b1,4);
        t2.BorrowBook(b2);
        t2.ReturnBook(b2 ,60);
        Console.ReadLine();
        

    }
}

