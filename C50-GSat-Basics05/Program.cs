using System;

namespace BookAssignment
{

    class Book
    {
        // Q1: private -> accessible ONLY inside the Book class
        private string password = "secret";
        internal int copiesInStock = 5;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            /*  #region 1
              //Add a private string password = "secret"; field to a Book class.Try to print it from Main(outside the class). What happens, and why?

              Console.WriteLine(book.password);
              // ERROR CS0122: 'Book.password' is inaccessible due to its protection level.
              // Why? 'private' members can only be used inside the class that declares them.
              // Main is in the Program class, so it cannot see 'password'.

              #endregion*/

            #region 2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main.Does it compile?Why?
            Console.WriteLine("copiesInStock: " + book.copiesInStock);
            // Compiles and prints 5.
            // Why? 'internal' means accessible from any code in the same project, Program and Book are in the same project, so it works.
            #endregion
        }
    }
}