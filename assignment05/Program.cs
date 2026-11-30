
using System;

namespace BookAssignment
{
    enum Genre { Fiction, NonFiction, Science }

    class Book
    {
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

            // 1) What happens when printing the private field password from Main?
            // A compile error occurs: CS0122 'Book.password' is inaccessible due to its protection level.
            // Why? Because a private member can only be accessed from inside the same class (Book).
            // Main is inside another class (Program), so it cannot see it. This is the Encapsulation principle.
            // Console.WriteLine(book.password);

            // 2) Does printing the internal field copiesInStock from Main compile? Why?
            // Yes, it compiles and prints 5.
            // Why? Because internal means the member is accessible from any code inside the same assembly (project).
            // Book and Program are in the same project, so Main can access it.
            // If Book was in a different project (DLL), it would not work.
            Console.WriteLine(book.copiesInStock);

            // 3) Set and print the public field Title from Main.
            // public means accessible from anywhere, so we can set and print it without any problem.
            book.Title = "C# Basics";
            Console.WriteLine(book.Title);

            // 4) Assign Genre.Science to the Genre property and print it.
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            // 5) Print the underlying int value of each enum member by casting to int.
            // An enum starts from 0 automatically, so the output is 0, 1, 2.
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            // 6) Cast an int into a Genre value.
            // 1 corresponds to NonFiction, so the output is NonFiction.
            int genreNumber = 1;
            Genre g = (Genre)genreNumber;
            Console.WriteLine(g);

            // 7) Convert a Genre value into a string using ToString().
            // The output is "Fiction".
            Genre genre = Genre.Fiction;
            string genreAsString = genre.ToString();
            Console.WriteLine(genreAsString);

            // 8) Convert a string into a Genre value using Enum.Parse().
            // Enum.Parse converts the text into an enum value, but it throws an exception if the text is invalid.
            // Use it only when you are sure the value is correct.
            string genreText = "Science";
            Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsed);

            // 9) Use Enum.TryParse() with an invalid value and print "Unknown genre" if it fails.
            // TryParse returns true/false without throwing an exception,
            // so it is the best choice when the value comes from a user or an external source.
            string invalidText = "Mystery";
            if (Enum.TryParse(invalidText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}