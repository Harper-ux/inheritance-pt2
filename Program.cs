using System;

namespace Inheretance_pt2
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }

        public Book(string title, string author, int pages)
        {
            Title = title;
            Author = author;
            Pages = pages;
        }

        public virtual void Read()
        {
            Console.WriteLine($"You are reading {Title} by {Author}, which has {Pages} pages.");
        }
    }

    public class AudioBook : Book
    {
        public string Format { get; set; }
        public int SizeMB { get; set; }

        public AudioBook(string title, string author, int pages, string format, int sizeMB)
            : base(title, author, pages)
        {
            Format = format;
            SizeMB = sizeMB;
        }

        public override void Read()
        {
            Console.WriteLine($"You are listening to {Title} by {Author} in {Format} format, size: {SizeMB}MB.");
        }
    }

    public class BookLocation
    {
        public string City { get; set; }
        public string Country { get; set; }

        public BookLocation(string city, string country)
        {
            City = city;
            Country = country;
        }

        public void DisplayLocation()
        {
            Console.WriteLine($"The book's location is: {City}, {Country}");
        }
    }

    public class RestrictedBook : Book
    {
        public string RestrictionLevel { get; set; }
        public RestrictedBook(string title, string author, int pages, string restrictionLevel)
            : base(title, author, pages)
        {
            RestrictionLevel = restrictionLevel;
        }
        public override void Read()
        {
            Console.WriteLine($"We are sorry due to new laws this book is banned :c {Title}, {Author}, {RestrictionLevel}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book myBook = new Book("The Great Gatsby", "F. Scott Fitzgerald", 180);
            myBook.Read();

            AudioBook myAudioBook = new AudioBook("1984", "George Orwell", 328, "MP3", 150);
            myAudioBook.Read();

            BookLocation myBookLocation = new BookLocation("New York", "USA");
            myBookLocation.DisplayLocation();

            RestrictedBook myRestrictedBook = new RestrictedBook("Gender Queer: A memoir", "Maia Kobabe", 214, "High");
            myRestrictedBook.Read();
        }
    }
}
