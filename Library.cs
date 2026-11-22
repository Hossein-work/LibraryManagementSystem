using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    internal class Library
    {
        private static Dictionary<long, Book> books = new Dictionary<long, Book>();
        private static Dictionary<int, Member> members = new Dictionary<int, Member>();
        private static HashSet<string> borroweds;

        internal static void AddBook(Book book)
        {
            
        }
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
        internal static string RegisterBook(Book book)
        {
            if (books.ContainsKey(book.Isbmn))
                return "Book is exist";
            else
            {
                books.Add(book.Isbmn, book);
                return "Operation was succesfully!!";
            }
        }
        internal static void BorrowBook(int memberId, string isbn)
        {

        }
    }
}
