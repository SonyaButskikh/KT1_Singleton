using System.Threading;

namespace KT1_Singleton
{
    public sealed class Singleton
    {
        private static Singleton _instance;
        private static readonly object _lock = new object();

        private int _accessCount;

        // Приватный конструктор
        private Singleton()
        {
            _accessCount = 0;
        }

        // Статическая точка доступа
        public static Singleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Singleton();
                        }
                    }
                }
                return _instance;
            }
        }

        // Бизнес-логика — подсчёт обращений
        public int IncrementAndGetCount()
        {
            return Interlocked.Increment(ref _accessCount);
        }
    }
}
