using Microsoft.VisualBasic;
using System.Drawing;

namespace C50_GSat_Basics05
{
    public class Program
    {



        //#region Question 1
        //// Question 1: Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

        //class Book
        //{
        //    private string password = "secret";

        //}

        //static void Main()
        //{
        //    Book b = new Book();
        //    Console.WriteLine(b.password);   //Because the password field is private, it cannot be accessed from outside the Book class.
        //}
        //#endregion


        //#region Question 2
        //// Question 2: Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?  Why?

        //class Book
        //{
        //    internal int copiesInStock = 5;
        //}

        //static void Main()
        //{
        //    Book b = new Book();
        //    Console.WriteLine(b.copiesInStock);  //Yes, it compiles because the copiesInStock field is internal

        //#endregion


        //#region Question 3
        //// Question 3: Add a public string Title; field to Book. Set it and print it from Main.

        //class Book
        //{
        //    public string Title;
        //}
        //static void Main(string[] args)
        //{
        //    Book b = new Book();
        //    b.Title = "The Great Gatsby";
        //    Console.WriteLine(b.Title);
        //}


        ////#endregion

        //#region Question 4

        //// Question 4: Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,assign it Genre.Science, and print it.

        //enum Genre { Fiction, NonFiction, Science }

        //class Book
        //{
        //    public Genre Genre { get; set; }
        //}

        //static void Main(string[] args)
        //{
        //    Book b = new Book();
        //    b.Genre = Genre.Science;
        //    Console.WriteLine(b.Genre);
        //}

        //#endregion


        //#region Question 5
        //// Question 5: Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

        //enum Genre { Fiction, NonFiction, Science }

        //class Book
        //{
        //    public Genre Genre { get; set; }
        //}

        //static void Main(string[] args)
        //{
        //    Genre fiction = Genre.Fiction;
        //    Genre nonFiction = Genre.NonFiction;
        //    Genre science = Genre.Science;

        //    Console.WriteLine((int)fiction);
        //    Console.WriteLine((int)nonFiction);
        //    Console.WriteLine((int)science);
        //}

        //#endregion

        //#region Question 6

        //// Question 6: Given int genreNumber = 1;, cast it into a Genre value and print the result.

        //enum Genre { Fiction, NonFiction, Science }

        //static void Main(string[] args)
        //{
        //    int genreNumber = 1;
        //    Genre genre = (Genre)genreNumber;
        //    Console.WriteLine(genre);
        //}

        //#endregion

        //#region Question 7

        //// Question 7: Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

        //enum Genre { Fiction, NonFiction, Science }

        //static void Main(string[] args)
        //{
        //    Genre genre = Genre.Fiction;
        //    Console.WriteLine(genre.ToString());
        //}

        //#endregion

        //#region Question 8
        //// Question 8: Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.

        //enum Genre { Fiction, NonFiction, Science }

        //static void Main(string[] args)
        //{
        //    string genreText = "Science";
        //    Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
        //    Console.WriteLine(genre);
        //}

        //#endregion

        #region Question 9
        // Question 9: Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to  attempt the conversion.Print "Unknown genre" if it fails.
        static void Main(string[] args)
        {
           

            string genreText = "Mystery";
            
            if (Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

        }

        #endregion



    }
}







