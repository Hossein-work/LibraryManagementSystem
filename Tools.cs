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
        internal static Queue<T> DelQueue<T>(this Queue<T> queue,T item) where T : IComparable<T> 
        {
            Queue<T> instance = new Queue<T>();
            while (queue.Count != 0)
            {
                T t = queue.Dequeue();
                if (t.CompareTo(item) != 0)
                    instance.Enqueue(t);
            }
            return instance;
        }
    }
}
