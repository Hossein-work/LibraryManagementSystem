namespace LibraryManagementSystem
{
    internal class Member
    {
        internal int Id;
        internal string Name;
        internal bool BorrowedBook;
        public Member(int id, string name)
        {
            BorrowedBook = false;
            Id = id;
            Name = name;
        }
    }
}
