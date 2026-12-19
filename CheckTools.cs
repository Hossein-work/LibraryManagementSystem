namespace LibraryManagementSystem
{
    internal partial class Library
    {
        internal static bool IsBookExist(long isbm) => books.ContainsKey(isbm);
        private static bool IsBorrowedBook(in Book book) => borrowedIsbns.Contains(book.Isbmn);
        internal static bool IsMemberExist(in int memberId) => members.ContainsKey(memberId);
        internal static bool IsBorrowedBookPerson(in int memberId) => members[memberId].BorrowedBook;
        internal static bool IsbookedBookPerson(in int memberId) => members[memberId].bookedBook;
    }
}
