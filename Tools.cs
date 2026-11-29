using ConsoleManager;

namespace LibraryManagementSystem
{
    internal static class Tools
    {
        internal static long GetIsbm()
        {
            OutPutManager.Print("Pleas enter ISBM of new book :");
            return InputeManager.RangeInput(10000000000, 9999999999999);
        }
    }
}
