using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal class Book
    {
        private long isbmn;
        internal string Title;
        internal string Author;
        internal bool IsAvailable;

        internal long Isbmn { get => isbmn;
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
            IsAvailable = false;
        }
    }
}
