namespace FastReflection
{
    internal sealed class ReadOnlyArray<T> : IReadOnlyList<T>
    {
        private readonly T[] _items;

        internal ReadOnlyArray(T[] items) => _items = items;

        public int Count => _items.Length;
        public T this[int index] => _items[index];

        public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_items).GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
