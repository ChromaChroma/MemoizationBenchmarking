using System.Collections;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using MemoryMapping.MMF.List;

namespace MemoryMappedFileCollections.List;

public class MMFPrimitiveList<T>
    : MmfPrimitiveListBase<T>
        , IList<T>
        // , IReadOnlyList<T>
    where T : unmanaged
{
    private IList<T> _listImplementation;

    public MMFPrimitiveList(string name, MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite)
        : base(name, access)
    {
    }


    public new int Length => base.Length;
    public new int Count => base.Count;
    public new bool IsReadOnly => base.IsReadOnly;
    public new T Get(int index) => base.Get(index);
    public new void Clear() => base.Clear();
    public new bool Contains(T item) => base.Contains(item);
    public new void CopyTo(T[] array, int arrayIndex) => base.CopyTo(array, arrayIndex);
    public new bool Remove(T item) => base.Remove(item);

    public IEnumerator<T> GetEnumerator()
    {
        int count = Count; // snapshot so it's stable during iteration
        for (int i = 0; i < count; i++)
        {
            yield return Get(i);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    

    public new int IndexOf(T item) => base.IndexOf(item);

    public new void Insert(int index, T item) => base.Insert(index, item);

    public new void RemoveAt(int index) => base.RemoveAt(index);

    public new T this[int index]
    {
        get => base[index];
        set => base[index] = value;
    }
}