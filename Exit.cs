namespace LibraryManagementSystem
{
    internal static class Exit
    {
        internal static Stack<Action<int>> Funcs = new Stack<Action<int>>();
        internal static void ExitOperation(int id)
        {
            Funcs.Pop().Invoke(id);
        }
    }
}
