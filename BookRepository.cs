namespace LibraryManagementSystem
{
    internal partial class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static HashSet<long> borrowedIsbns = new HashSet<long>();

        internal string AddBook(Book book)
        {
            if (books.ContainsKey(book.Isbn))
                return "The book is exist";
            else
            {
                books.Add(book.Isbn, book);
                reservationsByIsbn.Add(book.Isbn, new LinkedList<int>());
                SaveSystem.SaveData("books", books);
                SaveSystem.SaveData("reservationsByIsbn", reservationsByIsbn);
                return "Operation was succesfully!!";
            }
        }
    }
}
