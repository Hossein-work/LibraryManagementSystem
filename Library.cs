namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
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
        private static bool IsBorrowedBook(Book book) => borroweds.Contains(book.Isbmn.ToString());
    }
}
