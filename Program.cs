namespace Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            Book book = new Book();
            //  Console.WriteLine(book.password);
            // compiler error:inaccessible due to its protection level
            // The above line will give an error because the password field is private and cannot be accessed outside the Book class.
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q2
            Console.WriteLine(book.copiesInStock);
            // This line will work because the copiesInStock field is "internal" and can be accessed within the same assembly
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q3
            book.Title = "c# Programming";
            Console.WriteLine(book.Title);
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q4

            book.BookGenre = Genre.Science;
            Console.WriteLine(book.BookGenre);

            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q5
           
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q6
            int genreNumber = 1;
            Genre result = (Genre)genreNumber;
            Console.WriteLine(result);
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q7
            Genre genre = Genre.Fiction;
            string genreName = genre.ToString();
            Console.WriteLine(genreName);
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q8
            string genreString = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreString);
            Console.WriteLine(parsedGenre);
            #endregion
            Console.WriteLine("------------------------------------------------------------------------");
            #region Q9 

            string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre result2))
            {
                Console.WriteLine(result2);
            }
            else
            {
                Console.WriteLine("Unknown genre"); 
            }
            #endregion



        }
    }
}
