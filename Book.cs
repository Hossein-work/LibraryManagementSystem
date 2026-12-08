namespace LibraryManagementSystem
{
    internal class Book
    {
        private long isbmn;
        public string Title;
        public string Author;
        public bool IsAvailable;
        public Member? Borrower;

        public long Isbmn { get => isbmn;
            set
            {
                if (value > 9999999999999 || value < 10000000000)
                    throw new ArgumentOutOfRangeException();
                else isbmn = value;
            }
        }

        public Book(long isbmn, string title, string author)
        {
            Isbmn = isbmn;
            Title = title;
            Author = author;
            DefaultValue();
        }

        public void DefaultValue()
        {
            IsAvailable = true;
            Borrower = null;
        }
        public void GetValue(bool isAvailable, Member borrower)
        {
            IsAvailable = isAvailable;
            Borrower = borrower;
        }
    }
}
