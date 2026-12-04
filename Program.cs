using System.ComponentModel;
using System.Drawing;

namespace C__Basics_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why? 
            ////Console.WriteLine(book.password);
            //compile time error happen due to password is private, so it can only be accessed inside the Book class, not from Main.
            #endregion

            #region Q2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?
            ////Console.WriteLine(book.copiesInStock);
            //it will compile because its internal accsess modifier so it available at all the project not only book class
            #endregion

            #region Q3
            //Add a public string Title; field to Book. Set it and print it from Main. 
            ////book.Title = "sss";
            ////Console.WriteLine(book.Title);
            #endregion

            #region Q4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it. 
            ////book.genre = genre.Fiction;
            ////Console.WriteLine(book.genre);
            #endregion

            #region Q5
            //Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction,
            //and Genre.Science by casting each to int.
            ////Console.WriteLine((int)genre.Fiction);
            ////Console.WriteLine((int)genre.NonFiction);
            ////Console.WriteLine((int)genre.Science);

            #endregion

            #region Q6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result. 
            ////int genreNumber = 1;
            ////book.genre = (genre)genreNumber;
            ////Console.WriteLine(book.genre);
            #endregion

            #region Q7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            ////genre genre = genre.Fiction;
            ////Console.WriteLine(genre.ToString());
            #endregion

            #region Q8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result
            ////string genreText = "Science";
            ////genre genre = Enum.Parse<genre>(genreText);
            ////Console.WriteLine(genreText);
            #endregion

            #region Q9
            //Given string genreText = "Mystery"; (not a valid Genre value),
            // use Enum.TryParse() to attempt the conversion. Print "Unknown genre" if it fails.
            string genreText = "Mystery";
            if (Enum.TryParse<genre>(genreText, out genre result))
                Console.WriteLine(result);
            else
                Console.WriteLine("unknown genre");
            #endregion


        }
    }
}
