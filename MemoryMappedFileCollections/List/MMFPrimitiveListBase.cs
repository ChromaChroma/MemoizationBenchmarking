using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Threading;
using MemoryMappedFileCollections;

namespace MemoryMapping.MMF.List;

public class MmfPrimitiveListBase<T> where T : unmanaged
{
    private static readonly int SizeOfT = Marshal.SizeOf<T>();
    private const int DefaultInitialSize = 2;

    // Underlaying Array Layout in Memory: HEADER (32 BYTES)
    // | 4 byte: boolean flags              | BYTE layout: (isFresh, isReadOnly, 0, 0, 0, 0, 0, 0) + 3 BYTES padding
    // | 4 bytes: size int                  | (is size of array, until resized, then it is reassigned to the new ones size)
    // | 24 bytes: reserved for future use  |
    private MemoryMappedFile mmf;
    private MemoryMappedViewAccessor accessor;
    private readonly Mutex mutex;
    private readonly string mmfName;
    private string MMFName => $"{mmfName}__{_resizeCount}";
    private readonly MemoryMappedFileAccess mmfAccess;

    private const int HeaderSize = 32;
    private const int OffsetBooleanFlags = 0;
    private const int OffsetSize = 4; // Size of the allocated array in bytes
    private const int OffsetCount = 8; // Current number of items in the list
    private const int OffsetData = 32;

    private const Int32 bitmaskIsFresh = 1 << 31; // 1st bit: 1000 0000 ......
    private const Int32 bitmaskIsReadOnly = 1 << 30; // 1st bit: 1000 0000 ......

    private int TotalAllocatedSize;

    private int NrOfBytesAllocatedArraySize;
    
    private int _resizeCount = 0;


    // public int Count = 0;
    public int Length => Count;

    private readonly bool _isReadOnly = false;

    public bool IsReadOnly
    {
        get
        {
            return _isReadOnly;
            // Not managed by MMF datastore, but by the accessor for now

            // using (new MutexLock(mutex)) ;
            // PerformArrayFreshHandshake();
            // accessor.Read(OffsetBooleanFlags, out Int32 flags);
            // return (flags & bitmaskIsReadOnly) != 0;
        }
    }

    /// <summary>
    /// Capacity in number of bytes available in the underlying array.
    /// This is always a multiple of sizeof(T).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public int Capacity
    {
        get
        {
            using (new MutexLock(mutex)) ;

            PerformArrayFreshHandshake();
            accessor.Read(OffsetSize, out int capacity);
            return capacity;
        }
        set
        {
            using (new MutexLock(mutex)) ;

            PerformArrayFreshHandshake();
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Capacity cannot be less than 0.");;

            accessor.Write(OffsetSize, value);
        }
    }

    public int Count
    {
        get
        {
            using (new MutexLock(mutex)) ;

            PerformArrayFreshHandshake();
            accessor.Read(OffsetCount, out int count);
            return count;
        }
        private set
        {
            using (new MutexLock(mutex)) ;

            PerformArrayFreshHandshake();
            if (value < 0 || value > NrOfBytesAllocatedArraySize)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Count cannot be less than 0 or greater than the allocated array size.");

            accessor.Write(OffsetCount, value);
        }
    }


    protected MmfPrimitiveListBase(string name, MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite)
    {
        NrOfBytesAllocatedArraySize = DefaultInitialSize * SizeOfT;
        TotalAllocatedSize = HeaderSize + NrOfBytesAllocatedArraySize;

        mmfName = name;
        mmfAccess = access;
        mmf = MemoryMappedFile.CreateOrOpen(MMFName, TotalAllocatedSize, access);
        mutex = new Mutex(false, $"{name}Mutex", out var createdNew);
        accessor = mmf.CreateViewAccessor(0, TotalAllocatedSize);

        if (createdNew)
        {
            // Set the fresh flag to true and write the new size to metadata of new MMF
            SetBooleanFlag(accessor, bitmaskIsFresh, true);
            accessor.Write(OffsetSize, NrOfBytesAllocatedArraySize);
        }
        else
        {
            // Starts loop to check if the array is fresh
            // If not, it will update the MMF connection to the new size
            PerformArrayFreshHandshake();
        }


        if (access == MemoryMappedFileAccess.Read)
        {
            _isReadOnly = true;
        }
    }

    protected T Get(int index)
    {
        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        using (new MutexLock(mutex))
        {
            accessor.Read(OffsetData + index * SizeOfT, out T value);
            return value;
        }
    }

    public void Add(T item)
    {
        if (_isReadOnly) // If the list is read-only, we cannot add items
            throw new InvalidOperationException("Cannot add items to a read-only list.");

        using (new MutexLock(mutex))
        {
            PerformArrayFreshHandshake();
            if (Count >= Capacity / SizeOfT)
            {
                Resize();
            }

            accessor.Write(OffsetData + Count * SizeOfT, ref item);
            Count += 1;
        }
    }

    // IMPORTANT: Only call this method when the mutex is already acquired!
    private void PerformArrayFreshHandshake()
    {
        try
        {
            Retry:

            // IsFresh Check
            accessor.Read(OffsetBooleanFlags, out Int32 flags);
            if ((flags & bitmaskIsFresh) != 0) // flag bit == true
            {
                return;
            }

            //Array is not fresh
            accessor.Read(OffsetSize, out Int32 newSize); 
            UpdateMMFConnection(newSize);

            goto Retry;
        }
        catch
        {
            throw new InvalidOperationException(
                "Internal Error: Failed to perform array fresh handshake. The MMF might be corrupted or not initialized properly.");
        }
    }

    private void UpdateMMFConnection(int newSize)
    {
        using (new MutexLock(mutex))
        {
            _resizeCount++;
            NrOfBytesAllocatedArraySize = newSize;
            TotalAllocatedSize = HeaderSize + NrOfBytesAllocatedArraySize;
            

            var newMmf = MemoryMappedFile.CreateOrOpen(MMFName, TotalAllocatedSize, mmfAccess);
            var newAccessor = newMmf.CreateViewAccessor(0, TotalAllocatedSize);

            accessor.Dispose(); // Dispose old accessor
            mmf.Dispose(); // Dispose old MMF

            mmf = newMmf;
            accessor = newAccessor;
        }
    }

    private void Resize()
    {
        using (new MutexLock(mutex))
        {
            var oldNrOfBytesAllocatedArraySize = NrOfBytesAllocatedArraySize;
            NrOfBytesAllocatedArraySize *= 2;
            TotalAllocatedSize = HeaderSize + NrOfBytesAllocatedArraySize;

            // Outdate metadata of old MMF
            SetBooleanFlag(accessor, bitmaskIsFresh, false);
            accessor.Write(OffsetSize, NrOfBytesAllocatedArraySize);
            
            // Update the resize count for the new MMF name
            _resizeCount++;

            var newMmf = MemoryMappedFile.CreateOrOpen(MMFName, TotalAllocatedSize, mmfAccess);
            var newAccessor = mmf.CreateViewAccessor(0, TotalAllocatedSize);

            // Set the fresh flag to true and write the metadata  and data to new MMF
            SetBooleanFlag(newAccessor, bitmaskIsFresh, true);
            newAccessor.Write(OffsetSize, NrOfBytesAllocatedArraySize);
            newAccessor.Write(OffsetCount, Count);
            byte[] oldData = new byte[HeaderSize + oldNrOfBytesAllocatedArraySize];
            accessor.ReadArray(0, oldData, 0, HeaderSize + oldNrOfBytesAllocatedArraySize);
            newAccessor.WriteArray(0, oldData, 0, HeaderSize + oldNrOfBytesAllocatedArraySize);
            
            // Dispose old MMF and accessor
            accessor.Dispose();
            mmf.Dispose();

            // Update the accessor and MMF references
            mmf = newMmf;
            accessor = newAccessor;
        }
    }


    private void SetBooleanFlag(MemoryMappedViewAccessor accessorLocal, int flag, bool value)
    {
        using (new MutexLock(mutex))
        {
            accessorLocal.Read(OffsetBooleanFlags, out Int32 flags);
            if (value)
                flags |= flag; // set bit
            else
                flags &= ~flag; // clear bit
            accessorLocal.Write(OffsetBooleanFlags, flags);
        }
    }


    protected void Clear()
    {
        if (_isReadOnly) // If the list is read-only, we cannot clear items
            throw new InvalidOperationException("Cannot clear a read-only list.");

        using (new MutexLock(mutex)) ;

        PerformArrayFreshHandshake();
        Count = 0; // Reset count to 0
        // SetBooleanFlag(bitmaskIsFresh, true); // Set the fresh flag to true
        // accessor.Write(OffsetSize, NrOfBytesAllocatedArraySize); // Reset size to initial allocation
        // When implementing reference version, release any references (IF MANAGED) trimming is not automatically done.
    }

    protected bool Contains(T item)
    {
        using (new MutexLock(mutex)) ;

        PerformArrayFreshHandshake();
        for (int i = 0; i < Count; i++)
        {
            accessor.Read(OffsetData + i * SizeOfT, out T value);
            if (EqualityComparer<T>.Default.Equals(value, item))
            {
                return true;
            }
        }

        return false;
    }

    protected void CopyTo(T[] array, int arrayIndex)
    {
        using (new MutexLock(mutex)) ;
        PerformArrayFreshHandshake();

        if (array.Length == 0 || Count == 0)
            return;

        // Most invalid arg checks should be done by the accessor's method
        // Get range until Count as array from the accessor and then paste that into the other array
        accessor.ReadArray(OffsetData, array, arrayIndex, Count);
    }

    protected bool Remove(T item)
    {
        if (_isReadOnly) // If the list is read-only, we cannot remove items
            throw new InvalidOperationException("Cannot remove items from a read-only list.");

        using (new MutexLock(mutex)) ;
        PerformArrayFreshHandshake();

        for (int i = 0; i < Count; i++)
        {
            accessor.Read(OffsetData + i * SizeOfT, out T value);
            if (!EqualityComparer<T>.Default.Equals(value, item)) continue;

            // Shift items to the left
            for (int j = i; j < Count - 1; j++)
            {
                accessor.Read(OffsetData + (j + 1) * SizeOfT, out T nextValue);
                accessor.Write(OffsetData + j * SizeOfT, ref nextValue);
            }

            Count--; // Decrease count
            return true;
        }

        return false; // Item not found, nothing removed
    }


    public int IndexOf(T item)
    {
        using (new MutexLock(mutex)) ;
        PerformArrayFreshHandshake();

        for (int i = 0; i < Count; i++)
        {
            accessor.Read(OffsetData + i * SizeOfT, out T value);
            if (EqualityComparer<T>.Default.Equals(value, item))
            {
                return i; // Item found, return index
            }
        }

        return -1; // Item not found
    }

    public void Insert(int index, T item)
    {
        if (_isReadOnly) // If the list is read-only, we cannot insert items
            throw new InvalidOperationException("Cannot insert items into a read-only list.");

        if (index < 0 || index > Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Index must be within the bounds of the list.");

        using (new MutexLock(mutex))
        {
            PerformArrayFreshHandshake();
            if (Count >= NrOfBytesAllocatedArraySize / SizeOfT)
            {
                Resize();
            }

            // Shift items to the right
            for (int i = Count; i > index; i--)
            {
                accessor.Read(OffsetData + (i - 1) * SizeOfT, out T value);
                accessor.Write(OffsetData + i * SizeOfT, ref value);
            }

            // Insert the new item
            accessor.Write(OffsetData + index * SizeOfT, ref item);
            Count += 1;
        }
    }

    public void RemoveAt(int index)
    {
        if (_isReadOnly) // If the list is read-only, we cannot remove items
            throw new InvalidOperationException("Cannot remove items from a read-only list.");

        if (index < 0 || index >= Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Index must be within the bounds of the list.");

        using (new MutexLock(mutex))
        {
            PerformArrayFreshHandshake();

            // Shift items to the left
            for (int i = index; i < Count - 1; i++)
            {
                accessor.Read(OffsetData + (i + 1) * SizeOfT, out T nextValue);
                accessor.Write(OffsetData + i * SizeOfT, ref nextValue);
            }

            Count -= 1; // Decrease count
        }
    }

    public T this[int index]
    {
        get => Get(index);

        set
        {
            if (_isReadOnly) // If the list is read-only, we cannot set items
                throw new InvalidOperationException("Cannot set items in a read-only list.");

            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be within the bounds of the list.");

            using (new MutexLock(mutex))
            {
                PerformArrayFreshHandshake();
                accessor.Write(OffsetData + index * SizeOfT, ref value);
            }
        }
    }
}