namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static Dictionary<int, List<long>> ListOfBooksForEachPerson =
            new Dictionary<int, List<long>>();
        private static Dictionary<int, Member> members = new Dictionary<int, Member>();
        private static HashSet<string> borroweds = new HashSet<string>();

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
        internal static bool PermissionToLendBooks(out string message, int memberId)
        {
            Member member = members[memberId];
            if (member.BorrowedBook == false)
            {
                message = "This person has not borrowed a book.";
            return true;
        }
            message = ShowPersonBooks(memberId);
            return true;
        }
        internal static string ShowPersonBooks(int memberId)
        {
            if (!IsMemberExist(memberId,out Member member))
                return "Member is not exist!!";
            if (member.BorrowedBook == false)
                return "This person has not borrowed a book.";
            string booksList = string.Empty;
            int counter = 1;
            foreach (long isbmn in ListOfBooksForEachPerson[memberId])
                booksList += $"{counter}. {books[isbmn].Title}| isbmn : {isbmn}\n";
            return booksList;
        }
        private static bool IsBookExist(in Book book) => books.ContainsKey(book.Isbmn);
        private static bool IsMemberExist(in int memberID) => members.ContainsKey(memberID);
        private static bool IsMemberExist(in int memberID, out Member member)
        {
            if (members.ContainsKey(memberID))
            {
                member = members[memberID];
                return true;
        }
            else
        {
                member = new Member();
                return false;
            }
        }
        private static bool IsBorrowedBook(Book book) => borrowedIsbns.Contains(book.Isbmn);
        private static bool IsMemberExist(in int memberID) => members.ContainsKey(memberID);

    }
}
