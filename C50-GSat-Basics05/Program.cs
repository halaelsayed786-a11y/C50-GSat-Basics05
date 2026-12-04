using System;

class Book
{
    private string password = "secret";
}

class Program
{
    static void Main()
    #region 1
    //Add a private string password = "secret"; field to a Book class.Try to print it from Main(outside the class). What happens, and why?
    {
        Book myBook = new Book();
        
        Console.WriteLine(myBook.password);
    }
    #endregion
}
// Compile-time Error   'Book.password' is inaccessible 
// Why? 'private' members can only be used inside the class that declares them.
// Main is in the Program class, so it cannot see 'password'.
