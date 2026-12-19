using ConsoleManager;

namespace LibraryManagementSystem
{
    internal class Logs
    {
        public enum _LogType
        {
            BorrowLog,
            ReturnLog,
            AutomaticLending,
            ReservationBook,
            DereservationBook
        }
        internal  Member Member { get; set; }
        internal  Book Book { get; set; }
        public string Message = string.Empty;
        internal _LogType LogType;
        public Logs(Member member, Book book, _LogType logType)
        {
            Member = member;
            Book = book;
            LogType = logType;
        }
        internal void LogPrint()
        {
            OutPutManager.Print(Message, ConsoleColor.Blue);
        }
    }
}
