using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Threading;

namespace MemoryMappedFileCollections.Array;

public abstract class MMFPrimitiveArrayBase<T> : IDisposable where T : unmanaged
{
    private static readonly int SizeOfT = Marshal.SizeOf<T>();
private readonly MemoryMappedFile mmf;
    private readonly MemoryMappedViewAccessor accessor;
    private readonly Mutex mutex;

    protected readonly int Length;

    protected int Count
    {
        get => Length;
    }

    public bool IsReadOnly { get; } = false;

    protected MMFPrimitiveArrayBase(int size, string name, MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite)
    {
        Length = size;
        int totalBytes = Length * SizeOfT;

        mmf = MemoryMappedFile.CreateOrOpen(name, totalBytes, access);
        mutex = new Mutex(false, $"{name}Mutex");
        accessor = mmf.CreateViewAccessor(0, totalBytes);


        if (access == MemoryMappedFileAccess.Read)
        {
            IsReadOnly = true;
        }
    }

    protected T Get(long index)
    {
        if (index < 0 || index >= Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        mutex.WaitOne();
        try
        {
            accessor.Read(index * SizeOfT, out T value);
            return value;
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    protected T this[int index]
    {
        get => Get(index);
        set
        {
            if (index < 0 || index >= Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            mutex.WaitOne();
            try
            {
                long offset = index * SizeOfT;
                accessor.Write(offset, ref value);
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
    }

    public void Dispose()
    {
        mmf?.Dispose();
        accessor?.Dispose();
        mutex?.Dispose();
    }
}