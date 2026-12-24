namespace LibraryManagementSystem
{
    internal partial class Library
    {
        internal  bool IsBookExist(long isbm) => books.ContainsKey(isbm);
        private  bool IsBorrowedBook(in Book book) => borrowedIsbns.Contains(book.Isbn);
        internal  bool IsMemberExist(in int memberId) => members.ContainsKey(memberId);
        internal  bool IsBorrowedBookPerson(in int memberId) => members[memberId].BorrowedBook;
        internal  bool IsbookedBookPerson(in int memberId) => members[memberId].IsReserving;
    }
}
