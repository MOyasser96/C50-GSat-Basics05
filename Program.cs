using System.Threading.Channels;

namespace C50_GSat_Basics05
{
    public class Program
    {

        #region Question 1
        // Question 1: Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

        class Book
        {
            private string password = "secret";

        }

        static void Main()
        {
            Book b = new Book();
            Console.WriteLine(b.password);   //Because the password field is private, it cannot be accessed from outside the Book class.
        }
        #endregion


    }
}




