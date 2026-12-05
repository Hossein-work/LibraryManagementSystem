using ConsoleManager;

namespace LibraryManagementSystem
{
    internal class ProgramManager
    {
        internal static void RegisterBookM()
        {
            Book? book = GetBook();
            string message = string.Empty;
            if (book == null)
                message = "Book is exist!";
            else
                message = Library.AddBook(book);

            OutPutManager.Print(message, ConsoleColor.Yellow);
        }

        internal static void RegisterMemberM()
        {
            Member? member = GetMember();
            string message = string.Empty;
            if (member == null)
                message = "Member is exist!";
            else
                message = Library.RegisterMember(member);

            OutPutManager.Print(message, ConsoleColor.Yellow);
        }
        private static Book? GetBook()
        {
            long isbmn = Tools.GetIsbm();
            if (Library.IsBookExist(isbmn))
                return null;
            else
            {
                OutPutManager.Print("Pleas enter title of new book :");
                string? title = Console.ReadLine();
                OutPutManager.Print("Please enter author of new book :");
                string? author = Console.ReadLine();
                Book book = new Book(isbmn, title, author);
                return book;
            }
        }
        private static Member? GetMember()
        {
            OutPutManager.Print("Please enter id of new member :");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            if (Library.IsMemberExist(id))
                return null;
            else
            {
                OutPutManager.Print("Pleas enter name of new member :");
                string? name = Console.ReadLine();
                Member member = new Member(id, name);
                return member;
            }
        }
        internal static void LoginM()
        {
            OutPutManager.Print("Please enter the ID of the person in question:");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            if (Library.Login(id))
            {
                
                bool check = Library.IsBorrowedBookPerson(id);
                OutPutManager.Print(Library.MembersRO[id].Name, ConsoleColor.Yellow);
                if (check)
                {
                    string message = Library.ShowPersonBooks(id);
                    OutPutManager.Print("This person's book list is : \n" + message, ConsoleColor.Yellow);
                }
                else OutPutManager.Print("This person has not borrowed a book.", ConsoleColor.Yellow);

                string c = !check ? "(This option is not available.)" : "";
                OutPutManager.Print($"""
                    Please select the desired operation:
                    1. Borrow
                    2. Return {c}
                    """);
                byte input = InputeManager.RangeInput<byte>(1, 2);
                if (input == 1)
                    BorrowedBookM(id);
                else
                {
                    if (check)
                        ReturnBookM(id);
                    else
                        OutPutManager.Print("This person has not borrowed a book.", ConsoleColor.Red);
                }
            }
            else OutPutManager.Print("Member is not exist!!", ConsoleColor.Red);

        }
        private static void ReturnBookM(int memberId)
        {
            string message = string.Empty;
            OutPutManager.Print("Please enter book's number :");
            int input = InputeManager.RangeInput(1, Library.ListOfBooksForEachPersonRO.Count);
            message = Library.ReturnBook(input, memberId);
            OutPutManager.Print(message);

        }

        private static void BorrowedBookM(int memberId)
        {
            long isbmn = Tools.GetIsbm();
            OutPutManager.Print(Library.BorrowBook(memberId, isbmn));
        }

        internal static void ShowAllMemberM()
        {
            string message = Library.ShowAllMember();
            OutPutManager.Print(message,ConsoleColor.Yellow);
        }
        internal static void ShowAllBooksM()
        {
            string message = Library.ShowAllBooks();
            OutPutManager.Print(message, ConsoleColor.Yellow);
        }
    }
}
