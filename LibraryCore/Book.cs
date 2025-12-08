// LibraryCore/Book.cs
namespace LibraryCore
{
    public class Book
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Copies { get; set; }

        public Book(string code, string title, string author, int copies)
        {
            Code = code;
            Title = title;
            Author = author;
            Copies = copies;
        }
    }
}