namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static Dictionary<long, Queue<int>> reservationsByIsbn = new Dictionary<long, Queue<int>>();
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
                SaveSystem.SaveData("members", members);
                return "Operation was succesfully!!";
            }
        }
        internal static string AddBook(Book book)
        {
            books.Add(book.Isbmn, book);
            SaveSystem.SaveData("books", books);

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
        internal static string BorrowBook(int memberId, long isbm)
        {
            Member member = members[memberId];
            if (!IsBookExist(isbm))
                return "Book is not exist!!";
            Book book = books[isbm];
            if (IsBorrowedBook(book))
                return "Book is borrowed!!";
            if (member.BorrowedBook == false)
            {
                member.BorrowedBook = true;
                ListOfBooksForEachPerson.Add(member.Id, new List<long>());
            }
            ListOfBooksForEachPerson[member.Id].Add(book.Isbmn);
            borrowedIsbns.Add(isbm);
            book.IsAvailable = false;
            SaveAllData();
            return $"The book {book.Title} was lent to {member.Name}.";
        }
        internal static string ReturnBook(int input, int memberId)
        {
            long isbm = ListOfBooksForEachPerson[memberId][input - 1];
            ListOfBooksForEachPerson[memberId].RemoveAt(input - 1);
            if (ListOfBooksForEachPerson[memberId].Count == 0)
            {
                members[memberId].BorrowedBook = false;
                ListOfBooksForEachPerson.Remove(memberId);
            }
            borrowedIsbns.Remove(isbm);
            books[isbm].IsAvailable = true;
            SaveAllData();
            return "The book was returned to the library.";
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
        }
        internal static void LoadAllData()
        {
            SaveSystem.LoadData("books", ref books);
            SaveSystem.LoadData("ListOfBooksForEachPerson", ref ListOfBooksForEachPerson);
            SaveSystem.LoadData("members", ref members);
            SaveSystem.LoadData("borrowedIsbns", ref borrowedIsbns);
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
                string status = book.IsAvailable ? "Available" : "Deposit";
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
                if (reservationsByIsbn.ContainsKey(isbn))
                    reservationsByIsbn[isbn].Enqueue(id);
                else reservationsByIsbn.Add(isbn, new Queue<int>());

                return $"The book {books[isbn].Title} was reserved for {members[id].Name} ({members[id].Name} " +
                    $"is number {reservationsByIsbn.Count} in the queue).";
            }
        }
    }
}
