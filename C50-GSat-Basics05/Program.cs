using System;

namespace BookAssignment
{
    enum Genre { Fiction, NonFiction, Science }

    class Book
    {
        // Q1: private -> accessible ONLY inside the Book class
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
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

            /*#region 2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main.Does it compile?Why?
            Console.WriteLine("copiesInStock: " + book.copiesInStock);
            // Compiles and prints 5.
            // Why? 'internal' means accessible from any code in the same project, Program and Book are in the same project, so it works.
            #endregion*/

            //#region 3
            ////Add a public string Title; field to Book. Set it and print it from Main.
            //book.Title = "Clean Code";
            //Console.WriteLine("Title: " + book.Title);
            //#endregion

            /*#region 4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property toBook,assign it Genre.Science, and print it.
            book.Genre = Genre.Science;
            Console.WriteLine("Genre: " + book.Genre);
            #endregion*/

            //#region 5
            ////Using the Genre enum above, print the underlying int value ofGenre.Fiction,Genre.NonFiction, and Genre.Science by casting each to int.

            //Console.WriteLine("Fiction = " + (int)Genre.Fiction);       // 0
            //Console.WriteLine("NonFiction = " + (int)Genre.NonFiction); // 1
            //Console.WriteLine("Science = " + (int)Genre.Science);       // 2
            //#endregion

            //#region 6
            ////Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre fromNumber = (Genre)genreNumber;
            //Console.WriteLine("From int: " + fromNumber);               // NonFiction
            //#endregion

            //#region 7
            ////Given Genre genre = Genre.Fiction;, convert it into a string using ToString()and print it.
            //Genre genre = Genre.Fiction;
            //string genreString = genre.ToString();
            //Console.WriteLine("To string: " + genreString);             // Fiction
            //#endregion

            //#region 8
            ////Given string genreText = "Science";, convert it into a Genre value usingEnum.Parse() andprint the result.

            //string genreText = "Science";
            //Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine("Parsed: " + parsed);                     // Science

            //#endregion

            #region 9
            //Given string genreText = "Mystery"; (not a valid Genre value), useEnum.TryParse() toattempt the conversion. Print "Unknown genre" if it fails.

            string invalidText = "Mystery";
            if (Enum.TryParse(invalidText, out Genre result))
            {
                Console.WriteLine("Parsed: " + result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            Console.ReadLine();

            #endregion

        }
    }
}