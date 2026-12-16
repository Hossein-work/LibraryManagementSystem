namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Stack<string> lastAction = new Stack<string>();
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static Dictionary<long, Queue<int>> reservationsByIsbn = new Dictionary<long, Queue<int>>();
        private static Dictionary<int, List<long>> listOfReservationBookForEachPerson = new Dictionary<int, List<long>>();
        internal static IReadOnlyDictionary<int, List<long>> listOfReservationBookForEachPersonRO
        { get => listOfReservationBookForEachPerson.AsReadOnly(); }
        private static Dictionary<int, List<long>> ListOfBooksForEachPerson =
            new Dictionary<int, List<long>>();
        internal static IReadOnlyDictionary<int, List<long>> ListOfBooksForEachPersonRO
        { get => ListOfBooksForEachPerson.AsReadOnly(); }
        private static Dictionary<int, Member> members = new Dictionary<int, Member>();
        internal static IReadOnlyDictionary<int, Member> MembersRO { get => members; }
        private static HashSet<long> borrowedIsbns = new HashSet<long>();

        internal static string RegisterMember(Member member)
        {
            if (members.ContainsKey(member.Id))
                return "Id is exist";
            else
            {
                members.Add(member.Id, member);
                ListOfBooksForEachPerson.Add(member.Id, new List<long>());
                listOfReservationBookForEachPerson.Add(member.Id, new List<long>());
                SaveSystem.SaveData("members", members);
                return "Operation was succesfully!!";
            }
        }
        internal static string AddBook(Book book)
        {
            books.Add(book.Isbmn, book);
            reservationsByIsbn.Add(book.Isbmn, new Queue<int>());
            SaveSystem.SaveData("books", books);
            SaveSystem.SaveData("reservationsByIsbn", reservationsByIsbn);
            return "Operation was succesfully!!";

        }
        internal static bool Login(int memberId)
        {
            if (!IsMemberExist(memberId))
            {
                return false;
            }
            return true;
        }

        internal static string ShowPersonBooks(int memberId)
        {
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbmn in ListOfBooksForEachPerson[memberId])
            {
                booksList += $"{counter}. {books[isbmn].Title} | isbmn : {isbmn}\n";
                counter++;
            }

            return booksList;
        }
        internal static string BorrowBook(int memberId, long isbn)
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
            book.GetValue(false, member);
            lastAction.Push($"Borrow {ListOfBooksForEachPerson[memberId].Count} {memberId}");
            SaveAllData();
            return $"The book {book.Title} was lent to {member.Name}.";
        }
        internal static string ReturnBook(int input, int memberId)
        {
            long isbn = ListOfBooksForEachPerson[memberId][input - 1];
            ListOfBooksForEachPerson[memberId].RemoveAt(input - 1);
            if (ListOfBooksForEachPerson[memberId].Count == 0)
                members[memberId].BorrowedBook = false;


            borrowedIsbns.Remove(isbn);
            books[isbn].DefaultValue();
            string? outPut = AutomaticLending(isbn);
            string message = outPut + "The book was returned to the library.";
            lastAction.Push($"Return {memberId} {isbn}");
            SaveAllData();
            return message;
        }
        private static void ReturnBookWithISBN()
        {

        }
        private static string? AutomaticLending(long isbn)
        {
            if (reservationsByIsbn[isbn].Count != 0)
            {
                int id = reservationsByIsbn[isbn].Dequeue();
                return "(Automatic Lending) " + BorrowBook(id, isbn);
            }
            return null;
        }
        internal static bool IsBookExist(long isbm) => books.ContainsKey(isbm);
        private static bool IsBorrowedBook(in Book book) => borrowedIsbns.Contains(book.Isbmn);
        internal static bool IsMemberExist(in int memberId) => members.ContainsKey(memberId);
        internal static bool IsBorrowedBookPerson(in int memberId) => members[memberId].BorrowedBook;
        internal static bool IsbookedBookPerson(in int memberId) => members[memberId].bookedBook;

        internal static void SaveAllData()
        {
            SaveSystem.SaveData("books", books);
            SaveSystem.SaveData("ListOfBooksForEachPerson", ListOfBooksForEachPerson);
            SaveSystem.SaveData("members", members);
            SaveSystem.SaveData("borrowedIsbns", borrowedIsbns);
            SaveSystem.SaveData("reservationsByIsbn", reservationsByIsbn);
            SaveSystem.SaveData("listOfReservationBookForEachPerson", listOfReservationBookForEachPerson);
        }
        internal static void LoadAllData()
        {
            SaveSystem.LoadData("books", ref books);
            SaveSystem.LoadData("ListOfBooksForEachPerson", ref ListOfBooksForEachPerson);
            SaveSystem.LoadData("members", ref members);
            SaveSystem.LoadData("borrowedIsbns", ref borrowedIsbns);
            SaveSystem.LoadData("reservationsByIsbn", ref reservationsByIsbn);
            SaveSystem.LoadData("listOfReservationBookForEachPerson", ref listOfReservationBookForEachPerson);
        }

        internal static string ShowAllMember()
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

        internal static string ShowAllBooks()
        {
            string message = "List of All books :";
            int counter = 1;
            foreach (Book book in books.Values)
            {
                message += $"\n{counter}. {book.Title} [ISBN : {book.Isbmn}]";
                string status = book.IsAvailable ? "Available" : $"Deposited by {book.Borrower.Name}[ID : {book.Borrower.Id}]";
                message += $" ({status})";
                counter++;
            }

            return message;
        }

        internal static string ReservationBook(int id, long isbn)
        {
            if (books[isbn].IsAvailable == true)
            {
                BorrowBook(id, isbn);
                return $"The book {books[isbn].Title} was available and was lent to {members[id].Name}.";
            }
            else
            {
                if (!ListOfBooksForEachPerson[id].Contains(isbn))
                {
                    if (!reservationsByIsbn[isbn].Contains(id))
                    {
                        members[id].bookedBook = true;
                        listOfReservationBookForEachPerson[id].Add(isbn);
                        reservationsByIsbn[isbn].Enqueue(id);
                        lastAction.Push($"Reservation {id} {isbn}");
                        SaveAllData();
                    }
                    else return $"This book has already been reserved for this person. ({members[id].Name} " +
                            $"is number {reservationsByIsbn[isbn].Count} in the queue).";
                }
                else return "This person has already borrowed this book and cannot reserve it again.";

                return $"The book {books[isbn].Title} was reserved for {members[id].Name} ({members[id].Name} " +
                    $"is number {reservationsByIsbn[isbn].Count} in the queue).";
            }
        }

        internal static string ShowReservedBooks(int memberId)
        {
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbmn in listOfReservationBookForEachPerson[memberId])
            {
                booksList += $"{counter}. {books[isbmn].Title} | isbmn : {isbmn}\n";
                counter++;
            }

            return booksList;
        }

        internal static string DereservationBook(int memberId,long isbn)
        {
            reservationsByIsbn[isbn] = reservationsByIsbn[isbn].DelQueue(memberId);
            listOfReservationBookForEachPerson[memberId].Remove(isbn);
            if (listOfReservationBookForEachPerson[memberId].Count == 0)
                members[memberId].bookedBook = false;
            lastAction.Push($"Dereservation {memberId} {isbn}");
            SaveAllData();
            return $"Book {books[isbn].Title} was removed from the list of reserved books {members[memberId].Name}";
        }

        internal static string UndoLastAction()
        {
                string message = string.Empty;
            if (lastAction.Count > 0)
            {
                object[] obj = lastAction.Pop().Split();
                int a = Convert.ToInt32(obj[1]);
                long b = Convert.ToInt64(obj[2]);
                switch (obj[0])
                {
                    case "Borrow":
                        message = ReturnBook(a, (int)b);
                        break;
                    case "Return":
                        message = BorrowBook(a, b);
                        break;
                    case "Reservation":
                        message = DereservationBook(a, b);
                        break;
                    case "Dereservation":
                        message = ReservationBook(a, b);
                        break;
                }
            }
            else message = "No operation has been performed.";
            return message;
        }
    }
}
