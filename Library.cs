namespace LibraryManagementSystem
{
    internal partial class Library
    {

        internal static List<Logs> LogList = new List<Logs>();

        internal string ShowPersonBooks(int memberId)
        {
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbn in ListOfBooksForEachPerson[memberId])
            {
                booksList += $"{counter}. {books[isbn].Title} | isbn : {isbn}\n";
                counter++;
            }

            return booksList;
        }
        internal string BorrowBook(int memberId, long isbn)
        {
            Member member = members[memberId];
            if (!IsBookExist(isbn))
                return "Book is not exist!!";
            Book book = books[isbn];
            if (IsBorrowedBook(book))
                return "Book is borrowed!!";
            ListOfBooksForEachPerson[memberId].Add(isbn);
            member.BorrowedBook = true;
            borrowedIsbns.Add(isbn);
            book.SetValue(false, member);
            LogList.Add(new Logs(members[memberId], books[isbn], Logs._LogType.BorrowLog));
            SaveAllData();
            return $"The book {book.Title} was lent to {member.Name}.";
        }
        internal string ReturnBook(int input, int memberId, bool AutoLending)
        {
            long isbn = ListOfBooksForEachPerson[memberId][input - 1];
            ListOfBooksForEachPerson[memberId].RemoveAt(input - 1);
            if (ListOfBooksForEachPerson[memberId].Count == 0)
                members[memberId].BorrowedBook = false;


            borrowedIsbns.Remove(isbn);
            books[isbn].DefaultValue();
            LogList.Add(new Logs(members[memberId], books[isbn], Logs._LogType.ReturnLog));
            string? outPut = AutomaticLending(isbn, AutoLending);
            string message = outPut + "The book was returned to the library.";
            SaveAllData();
            return message;
        }
        private string? AutomaticLending(long isbn, bool AutoLending)
        {
            if (reservationsByIsbn[isbn].Count != 0 && AutoLending)
            {
                int id = reservationsByIsbn[isbn].First.Value;
                listOfReservationBookForEachPerson[id].Remove(isbn);
                string message = "(Automatic Lending) " + BorrowBook(id, isbn);
                reservationsByIsbn[isbn].Remove(id);
                LogList.Add(new Logs(members[id], books[isbn], Logs._LogType.AutomaticLending));
                return message;
            }
            return null;
        }


        

        internal string ShowAllMember()
        {

            int n = members.Count;
            string message = string.Empty;
            int counter = 1;
            foreach (var value in members.Values)
            {
                message += $"\n{counter}. {value.Name} | ID : {value.Id}\n";
                if (value.BorrowedBook == false)
                    message += "This person has not borrowed a book.\n";
                else
                {
                    message += "List of books :\n";
                    foreach (long isbn in ListOfBooksForEachPerson[value.Id])
                        message += books[isbn].Title + '\n';
                }

                counter++;
            }
            return message;
        }

        internal string ShowAllBooks()
        {
            string message = "List of All books :";
            int counter = 1;
            foreach (Book book in books.Values)
            {
                message += $"\n{counter}. {book.Title} [ISBN : {book.Isbn}]";
                string status = book.IsAvailable ? "Available" : $"Deposited by {book.Borrower.Name}[ID : {book.Borrower.Id}]";
                message += $" ({status})";
                counter++;
            }

            return message;
        }

        

        internal string ShowReservedBooks(int memberId)
        {
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbn in listOfReservationBookForEachPerson[memberId])
            {
                booksList += $"{counter}. {books[isbn].Title} | isbn : {isbn}\n";
                counter++;
            }
            return booksList;
        }
    }
}
