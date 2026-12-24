namespace LibraryManagementSystem
{
    internal class Book
    {
        private long isbn;
        public string Title;
        public string Author;
        public bool IsAvailable;
        public Member? Borrower;

        public long Isbn { get => isbn;
            set
            {
                if (value > 9999999999999 || value < 10000000000)
                    throw new ArgumentOutOfRangeException();
                else isbn = value;
            }
        }

        public Book(long isbn, string title, string author)
        {
            Isbn = isbn;
            Title = title;
            Author = author;
            DefaultValue();
        }

        public void DefaultValue()
        {
            IsAvailable = true;
            Borrower = null;
        }
        public void SetValue(bool isAvailable, Member borrower)
        {
            IsAvailable = isAvailable;
            Borrower = borrower;
        }
    }
}
