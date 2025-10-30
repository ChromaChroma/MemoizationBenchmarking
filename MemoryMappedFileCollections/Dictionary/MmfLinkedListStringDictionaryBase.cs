using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Threading;

namespace MemoryMappedFileCollections.Dictionary;

// TODO:
//  Performance upgrade choices:
//  - Add hashbucketing 
//  - Stream instead of Accessor for linear accessing?
//  - Use spans for zero-copy
public class MmfLinkedListStringDictionaryBase : VersionManagedMmfDataStructure
{
    public static readonly int[] Primes =
    [
        3, 7, 11, 17, 23, 29, 37, 47, 59, 71, 89, 107, 131, 163, 197, 239, 293, 353, 431, 521, 631, 761, 919,
        1103, 1327, 1597, 1931, 2333, 2801, 3371, 4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591,
        17519, 21023, 25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363, 156437,
        187751, 225307, 270371, 324449, 389357, 467237, 560689, 672827, 807403, 968897, 1162687, 1395263,
        1674319, 2009191, 2411033, 2893249, 3471899, 4166287, 4999559, 5999471, 7199369
    ];

    [StructLayout(LayoutKind.Sequential)]
    private struct Header
    {
        public uint Magic; // e.g. 0xCAFEBABE
        public int version;
        public long BytesUsed;
        [MarshalAs(UnmanagedType.I1)] public bool IsCurrent;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    private struct EntryHeader
    {
        public int Index;
        public int Next; // 0 will work as end of list as 0 offset would be in the header, so we can safely use it.
        public int SizeOfKey;
        public int SizeOfValue;
        
        // Not in header due to variable size
        // public string Key;
        // public string Value;
    }
    //
    // private const int DefaultByteDataCapacity = 1024 * 1024; // 1000 * 4 entries, assuming simple 4 byte TKey and TValue

    // Offsets within each entry
    private const int IndexOffset = 0;
    private const int NextOffset = 4;
    private const int SizeOfKeyOffset = 8;
    private const int SizeOfValueOffset = 12;
    private const int KeyOffset = 16;
    private readonly int _headerSize = Marshal.SizeOf<Header>();
    private readonly int _entryHeaderSize = Marshal.SizeOf<EntryHeader>();

    // Backing Data Structure objects
    private MemoryMappedFile _mmf;
    private MemoryMappedViewAccessor _accessor;
    protected readonly Mutex Mutex;
    // private readonly EventWaitHandle _ewh;
    // private readonly RegisteredWaitHandle _rwh;

    // Configuration fields
    private readonly MemoryMappedFileAccess _mmfAccess;
    private readonly string _mmfName;

    protected MmfLinkedListStringDictionaryBase(
        string name,
        MemoryMappedFileAccess access,
        string memFile,
        string memPath,
        int byteDataCapacity)
        : base(name, byteDataCapacity)
    {
        _mmfName = name;
        _mmfAccess = access;

        string filePath = $@"{memPath}\{memFile}";

        using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
        {
            fs.SetLength(byteDataCapacity); // sets file size
            _mmf = MemoryMappedFile.CreateFromFile(fs, null, byteDataCapacity, MemoryMappedFileAccess.ReadWrite, HandleInheritability.None, true);
            
        }
        // _mmf = MemoryMappedFile.CreateFromFile(filePath, FileMode.OpenOrCreate, name);
        
        
        _accessor = _mmf.CreateViewAccessor();
        Mutex = new Mutex(false, $"{name}Mutex", out bool createdNew);
        
        if (createdNew)
        {
            // If Mmf is newly made, initialize its header 
            Header header = new Header
            {
                Magic = 0xCAFEBABE,
                version = 1,
                IsCurrent = true
            };
            _accessor.Write(0, ref header);
        }
    }

    protected override void ValidateVersionOfMmf()
    {
  
    }

    // private void Resize()
    // {
    // }
    protected long GetCapacity()
    {
        return _accessor.Capacity;
    }
    protected long GetBytesUsed()
    {
        _accessor.Read(0, out Header header);
        return header.BytesUsed;
    }

    protected void AddInternal(string key, string value)
    {
        // ValidateVersionOfMmf();
        if (!(_accessor.CanRead || _accessor.CanWrite))
            throw new InvalidOperationException(
                "Internal: MMF accessor is does not have the required Read/Write permissions.");
        int currentPositionOffset = _headerSize;

        while (true)
        {
            // LOGIC IF WE HANDLE DUPLICATE INSERTS/ADDS OF KEYS
            // int keySize = _accessor.ReadInt32(currentPositionOffset + SizeOfKeyOffset);
            // byte[] keyBytes = new byte[keySize];
            // _accessor.ReadArray(currentPositionOffset + KeyOffset, keyBytes, 0, keySize);
            // string entryKey = System.Text.Encoding.Default.GetString(keyBytes);
            // if (key == entryKey)
            // {
            //     // TODO decide:
            //     //  Overwrite, Overwrite is logical, but cannot in current array structure.
            //     //  ignore,
            //     //  throw exception? Since we dont expect an add, if key exists and is retrieved.
            //     throw new ArgumentException("INTERNAL: An item with the same key has already been added.");
            // }

            _accessor.Read(currentPositionOffset, out EntryHeader eh);

            if (eh.Next is not 0) //not end of list
            {
                currentPositionOffset = eh.Next;
                continue;
            }

            int newEntryPosition = currentPositionOffset;
            if (eh.SizeOfKey != 0) // Check to determine if this is the first entry
            {
                newEntryPosition += KeyOffset + eh.SizeOfKey + eh.SizeOfKey;
            }

            byte[] newKeyBytes = System.Text.Encoding.UTF8.GetBytes(key);
            byte[] newValueBytes = System.Text.Encoding.UTF8.GetBytes(value);

            if (newEntryPosition + _entryHeaderSize + newKeyBytes.Length + newValueBytes.Length > _accessor.Capacity)
            {
                // Resize if Size of new entry exceeds current capacity of bytes
                throw new IndexOutOfRangeException("Backing MMF is too small");
                // Resize();
            }

            //Write new entry
            _accessor.Write(newEntryPosition + NextOffset, 0);
            _accessor.Write(newEntryPosition + SizeOfKeyOffset, newKeyBytes.Length);
            _accessor.Write(newEntryPosition + SizeOfValueOffset, newValueBytes.Length);
            _accessor.WriteArray(newEntryPosition + KeyOffset, newKeyBytes, 0, newKeyBytes.Length);
            _accessor.WriteArray(newEntryPosition + KeyOffset + newKeyBytes.Length, newValueBytes, 0,
                newValueBytes.Length);

            if (eh.SizeOfKey != 0)
            {
                // update previous entry's next value
                _accessor.Write(currentPositionOffset + NextOffset, newEntryPosition);
            }
            
            _accessor.Read(0, out Header header);
            header.BytesUsed = newEntryPosition + KeyOffset + newKeyBytes.Length + newValueBytes.Length; // End of inserted entry
            _accessor.Write(0, ref header);


            return;
        }
    }
    
    protected bool TryGetValueInternal(string key, out string value)
    { 
        // ValidateVersionOfMmf();
        if (!(_accessor.CanRead || _accessor.CanWrite))
            throw new InvalidOperationException(
                "Internal: MMF accessor is does not have the required Read/Write permissions.");
        
        int currentPositionOffset = _headerSize;
        while (true)
        {
            _accessor.Read(currentPositionOffset, out EntryHeader eh);

            byte[] keyBytes = new byte[eh.SizeOfKey];
            _accessor.ReadArray(currentPositionOffset + KeyOffset, keyBytes, 0, eh.SizeOfKey);
            string entryKey = System.Text.Encoding.Default.GetString(keyBytes);

            if (key == entryKey)
            {
                byte[] valueBytes = new byte[eh.SizeOfValue];
                _accessor.ReadArray(currentPositionOffset + KeyOffset + eh.SizeOfKey, valueBytes, 0, eh.SizeOfValue);
                value = System.Text.Encoding.Default.GetString(valueBytes);
                return true;
            }

            if (eh.Next is 0) // End of list
            {
                break;
            }

            currentPositionOffset = eh.Next;
        }

        value = null;
        return false;
    }

    public IEnumerator<KeyValuePair<string, string>> GetEnumeratorInternal()
    {
        // ValidateVersionOfMmf();

        if (!(_accessor.CanRead || _accessor.CanWrite))
            throw new InvalidOperationException(
                "Internal: MMF accessor does not have the required Read/Write permissions.");

        int currentPositionOffset = _headerSize;

        while (true)
        {
            _accessor.Read(currentPositionOffset, out EntryHeader eh);

            // Read key (but discard it, since we only want values)
            byte[] keyBytes = new byte[eh.SizeOfKey];
            _accessor.ReadArray(currentPositionOffset + KeyOffset, keyBytes, 0, eh.SizeOfKey);
            string entryKey = System.Text.Encoding.Default.GetString(keyBytes);

            // Read value
            byte[] valueBytes = new byte[eh.SizeOfValue];
            _accessor.ReadArray(currentPositionOffset + KeyOffset + eh.SizeOfKey, valueBytes, 0, eh.SizeOfValue);
            var value = System.Text.Encoding.Default.GetString(valueBytes);
                
            yield return new KeyValuePair<string, string>(entryKey, value);

            if (eh.Next <= 0) // End of list
                yield break;

            currentPositionOffset = eh.Next;
        }
        
    }

}