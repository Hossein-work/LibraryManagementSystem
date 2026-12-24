using System.Reflection.Metadata;

namespace LibraryManagementSystem
{
    internal class Member
    {
        private int id;
        public string Name;
        public bool BorrowedBook;
        public bool IsReserving;

        public int Id
        {
            get => id;
            set
            {
                if (value < 0 || value > int.MaxValue)
                    throw new ArgumentOutOfRangeException();
                else id = value;
            }
            
        }

        public Member(int id, string name)
        {
            BorrowedBook = false;
            IsReserving = false;
            Id = id;
            Name = name;
        }
    }
}
