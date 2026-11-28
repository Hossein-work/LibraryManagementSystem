using ConsoleManager;

namespace LibraryManagementSystem
{
    internal class ProgramManager
    {
        internal static void RegisterBookM()
        {
            Book book = GetBook();
            string message = Library.AddBook(book);
            OutPutManager.Print(message);
        }

        internal static void RegisterMemberM()
        {
            Member member = GetMember();
            string message = Library.RegisterMember(member);
            OutPutManager.Print(message);
        }
        private static Book GetBook()
        {
            OutPutManager.Print("Pleas enter ISBMN of new book :");
            long isbmn = InputeManager.RangeInput(10000000000, 9999999999999);
            OutPutManager.Print("Pleas enter title of new book :");
            string? title = Console.ReadLine();
            OutPutManager.Print("Please enter author of new book :");
            string? author = Console.ReadLine();
            Book book = new Book(isbmn, title, author);
            return book;
        }
        private static Member GetMember()
        {
            OutPutManager.Print("Pleas enter name of new member :");
            string? name = Console.ReadLine();
            OutPutManager.Print("Please enter id of new member :");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            Member member = new Member(id, name);
            return member;
        }
        internal static void BorrowedBookM()
        {
            OutPutManager.Print("Please enter the ID of the person in question:");
            int id = InputeManager.RangeInput(0, int.MaxValue);
            OutPutManager.Print( Library.ShowPersonBooks(id),ConsoleColor.White);
        }

    }
}
