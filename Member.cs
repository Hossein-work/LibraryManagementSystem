namespace LibraryManagementSystem
{
    internal struct Member
    {
        internal int Id;
        internal string Name;
        internal bool BorrowedBook = false;
        public Member(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
