using System.Collections;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;

namespace MemoryMappedFileCollections.Array;

public class MMFPrimitivePrimitiveArray<T> : MMFPrimitiveArrayBase<T>, IEnumerable<T> where T : unmanaged
{
    public MMFPrimitivePrimitiveArray(int size, string name, MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite)
        : base(size, name, access)
    {
    }

    public new T Get(long index) => base.Get(index);

    public new T this[int index]
    {
        get => base[index];
        set => base[index] = value;
    }

    public IEnumerator<T> GetEnumerator()
    {
        long count = Count; // snapshot so it's stable during iteration
        for (long i = 0; i < count; i++)
        {
            yield return Get(i);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}