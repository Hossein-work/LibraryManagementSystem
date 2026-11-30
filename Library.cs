namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static Dictionary<int, List<long>> ListOfBooksForEachPerson =
            new Dictionary<int, List<long>>();
        internal static IReadOnlyDictionary<int, List<long>> ListOfBooksForEachPersonRO
        { get => ListOfBooksForEachPerson.AsReadOnly(); }
        private static Dictionary<int, Member> members = new Dictionary<int, Member>();
        private static HashSet<long> borrowedIsbns = new HashSet<long>();

        internal static string RegisterMember(Member member)
        {
            if (members.ContainsKey(member.Id))
                return "Member is exist";
            else
            {
                members.Add(member.Id, member);
                return "Operation was succesfully!!";
            }
        }
        internal static string AddBook(Book book)
        {
            if (IsBookExist(book))
                return "Book is exist";
            else
            {
                books.Add(book.Isbmn, book);
                return "Operation was succesfully!!";
            }
        }
        internal static bool Login(int memberId)
        {
            if (!IsMemberExist(memberId))
            {
                return false;
            }
            return true;
        }
        internal static bool PermissionToLendAndReturnBooks(out string message, int memberId,bool outPutBoolian)
        {
            Member member = members[memberId];
            if (member.BorrowedBook == false)
            {
                message = "This person has not borrowed a book.";
                return outPutBoolian;
            }
            message = ShowPersonBooks(memberId);
            return true;
        }
        internal static string ShowPersonBooks(int memberId)
        {
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbmn in ListOfBooksForEachPerson[memberId])
                booksList += $"{counter}. {books[isbmn].Title}| isbmn : {isbmn}\n";
            return booksList;
        }
        internal static string BorrowBook(int memberId, long isbm)
        {
            Member member = members[memberId];
            if (!IsBookExist(isbm, out Book book))
                return "Book is not exist!!";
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
            return $"The book {book.Title} was lent to {member.Name}.";
        }
        //internal static string ReturnBook(Member member, Book book)
        //{
        //    if (!IsBorrowedBook)
        //}
        private static bool IsBookExist(Book book) => books.ContainsKey(book.Isbmn);
        private static bool IsBookExist(long isbm,out Book book)
        {
            if (books.ContainsKey(isbm))
            {
                book = books[isbm];
                return true;
            }
            else
            {
                book = new Book();
                return false;
            }
        }
        private static bool IsBorrowedBook(Book book) => borrowedIsbns.Contains(book.Isbmn);
        private static bool IsMemberExist(in int memberID) => members.ContainsKey(memberID);

    }
}
