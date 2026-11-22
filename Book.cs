using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal struct Book
    {
        internal long Isbmn;
        internal string Title;
        internal string Author;
        internal bool IsAvailable;
        public Book(long isbmn, string title, string author)
        {
            Isbmn = isbmn;
            Title = title;
            Author = author;
            IsAvailable = false;
        }
    }
}
