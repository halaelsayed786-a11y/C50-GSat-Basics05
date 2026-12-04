using System;

class Book
{
    private string password = "secret";
}

class Program
{
    static void Main()
    {
        Book myBook = new Book();
        
        Console.WriteLine(myBook.password);
    }
}
// Compile-time Error   'Book.password' is inaccessible 
// Why? 'private' members can only be used inside the class that declares them.
// Main is in the Program class, so it cannot see 'password'.
