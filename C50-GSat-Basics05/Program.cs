using System;

namespace BookAssignment
{

    class Book
    {
        // Q1: private -> accessible ONLY inside the Book class
        private string password = "secret";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region 1
            //Add a private string password = "secret"; field to a Book class.Try to print it from Main(outside the class). What happens, and why?

            Console.WriteLine(book.password);
            // ERROR CS0122: 'Book.password' is inaccessible due to its protection level.
            // Why? 'private' members can only be used inside the class that declares them.
            // Main is in the Program class, so it cannot see 'password'.

            #endregion
        }
    }
}