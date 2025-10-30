using System;
using System.Collections;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace MemoryMappedFileCollections.MMFCollections;

public class MutexLock : IDisposable
{
    private readonly Mutex _mutex;

    public MutexLock(Mutex mutex)
    {
        _mutex = mutex ?? throw new ArgumentNullException(nameof(mutex));
        _mutex.WaitOne();
    }

    public void Dispose()
    {
        _mutex.ReleaseMutex();
    }
}

public class MmfLinkedListStringDictionary : MmfLinkedListStringDictionaryBase,
    System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string, string>>
{
    // private const long DefaultByteDataCapacity = 17_179_869_184; // 17.179.869.184 bytes = 17GB = 1024 * 1024 * 1024 * 16
    private const long DefaultByteDataCapacity = 179_869_184; // 17.179.869.184 bytes = 17GB = 1024 * 1024 * 1024 * 16

    public MmfLinkedListStringDictionary(string name,
        MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite,
        string memFile = "Memoization.data",
        string memPath = @"c:\.StrykData",
        long byteDataCapacity = DefaultByteDataCapacity)
        : base(name, access, memFile, memPath, byteDataCapacity)
    {
    }

    public void Add(string key, string value)
    {
        // var sw = new Stopwatch();
        // sw.Start();
        using (new MutexLock(Mutex)) ;
        // Console.WriteLine($"Adding (Aquiring Mutex): {sw.ElapsedMilliseconds}ms");
        AddInternal(key, value);
        // Console.WriteLine($"Adding (Done): {sw.ElapsedMilliseconds}ms");
    }

    public bool TryGetValue(string key, out string value)
    {
        using (new MutexLock(Mutex)) ;
        return TryGetValueInternal(key, out value);
    }

    public new long GetBytesUsed()
    {
        using (new MutexLock(Mutex)) ;
        return base.GetBytesUsed();
    }

    public Mutex GetMutex()
    {
        return Mutex;
    }

    public System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, string>>
        GetEnumerator()
    {
        return GetEnumeratorInternal();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public abstract class VersionManagedMmfDataStructure
{
    [StructLayout(LayoutKind.Sequential)]
    private struct ControlMapHeaderMinimal
    {
        public uint Magic; // sanity check
        public int CurrentMapId; // active MMF id
        public int Version; // optional: can help clients detect updates
        public long DataCapacity; // optional: can help clients detect updates
    }

    private readonly string _baseName; // base name of normal MMF
    private readonly long _baseDataCapacity;
    public readonly MemoryMappedFile _controlMmf;
    public readonly MemoryMappedViewAccessor _controlAccessor;

    protected VersionManagedMmfDataStructure(string baseName, long baseDataCapacity)
    {
        _baseName = baseName;
        _baseDataCapacity = baseDataCapacity;
        _controlMmf = MemoryMappedFile.CreateOrOpen(
            $"{_baseName}_Control",
            Marshal.SizeOf<ControlMapHeaderMinimal>(),
            MemoryMappedFileAccess.ReadWrite
        );
        _controlAccessor = _controlMmf.CreateViewAccessor(0, Marshal.SizeOf<ControlMapHeaderMinimal>(),
            MemoryMappedFileAccess.ReadWrite);

        _controlAccessor.Read(0, out ControlMapHeaderMinimal header);
        InitializeIfNeeded(header);
    }

    private void InitializeIfNeeded(ControlMapHeaderMinimal header)
    {
        if (header.Magic != 0xCAFEBABE)
        {
            // Initialize the control map if it's not already initialized
            header.Magic = 0xCAFEBABE;
            header.CurrentMapId = 1; // Start with map ID 1
            header.Version = 1;
            header.DataCapacity = _baseDataCapacity;
            _controlAccessor.Write(0, ref header);
        }
    }

    protected int GetNewestVersion()
    {
        _controlAccessor.Read(0, out ControlMapHeaderMinimal header);
        return header.Version;
    }

    protected long GetNewestDataCapacity()
    {
        _controlAccessor.Read(0, out ControlMapHeaderMinimal header);
        return header.DataCapacity;
    }

    protected string GetNewestVersionMmfName()
    {
        _controlAccessor.Read(0, out ControlMapHeaderMinimal header);
        return $"{_baseName}_{header.Version}";
    }

    protected int UpdateToNewVersion(int newDataCapacity)
    {
        _controlAccessor.Read(0, out ControlMapHeaderMinimal header);
        if (newDataCapacity < header.DataCapacity)
        {
            throw new ArgumentException("INTERNAL: currently now allowed to decrease size of MMF");
        }

        header.DataCapacity *= 2;
        int newVersion = header.Version + 1;
        header.Version = newVersion;
        _controlAccessor.Write(0, ref header);
        return newVersion;
    }

    /// Call this method to validate if the version of the underlaying MMF is current. If not, update the MMF.
    protected abstract void ValidateVersionOfMmf();
}

public static class HashUtils32
{
    public static uint MurmurHash3_x86_32(byte[] data, uint seed = 0)
    {
        const uint c1 = 0xcc9e2d51;
        const uint c2 = 0x1b873593;

        int length = data.Length;
        int nblocks = length / 4;

        uint h1 = seed;

        // Body - process in 4-byte blocks
        for (int i = 0; i < nblocks; i++)
        {
            int index = i * 4;
            uint k1 = BitConverter.ToUInt32(data, index);

            k1 *= c1;
            k1 = Rotl32(k1, 15);
            k1 *= c2;

            h1 ^= k1;
            h1 = Rotl32(h1, 13);
            h1 = h1 * 5 + 0xe6546b64;
        }

        // Tail - remaining bytes
        int tailIndex = nblocks * 4;
        uint k2 = 0;

        switch (length & 3)
        {
            case 3:
                k2 ^= (uint)data[tailIndex + 2] << 16;
                goto case 2;
            case 2:
                k2 ^= (uint)data[tailIndex + 1] << 8;
                goto case 1;
            case 1:
                k2 ^= data[tailIndex];
                k2 *= c1;
                k2 = Rotl32(k2, 15);
                k2 *= c2;
                h1 ^= k2;
                break;
        }

        // Finalization
        h1 ^= (uint)length;
        h1 = FMix(h1);

        return h1;
    }

    private static uint Rotl32(uint x, int r) => (x << r) | (x >> (32 - r));

    private static uint FMix(uint h)
    {
        h ^= h >> 16;
        h *= 0x85ebca6b;
        h ^= h >> 13;
        h *= 0xc2b2ae35;
        h ^= h >> 16;
        return h;
    }
}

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

    private readonly int _bucketTableOffset = Marshal.SizeOf<Header>();
    private static readonly uint _numBuckets = 1_000_000; // A prime number
    private readonly uint _bucketTableSize = _numBuckets * sizeof(int); // _numBuckets * sizeof(int)


    protected MmfLinkedListStringDictionaryBase(
        string name,
        MemoryMappedFileAccess access,
        string memFile,
        string memPath,
        long byteDataCapacity)
        : base(name, byteDataCapacity)
    {
        _mmfName = name;
        _mmfAccess = access;

        string filePath = $@"{memPath}\{memFile}";

        using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite,
                   FileShare.ReadWrite))
        {
            fs.SetLength(byteDataCapacity); // sets file size
            _mmf = MemoryMappedFile.CreateFromFile(fs, null, byteDataCapacity, MemoryMappedFileAccess.ReadWrite,
                HandleInheritability.None, true);
        }
        // _mmf = MemoryMappedFile.CreateFromFile(filePath, FileMode.OpenOrCreate, name);

        _accessor = _mmf.CreateViewAccessor();
        Mutex = new Mutex(false, $"{name}Mutex", out bool createdNew);

        if (createdNew)
        {
            // If Mmf is newly made, initialize its header
            Header header = new Header
                { Magic = 0xCAFEBABE, version = 1, IsCurrent = true, BytesUsed = _headerSize + _bucketTableSize };
            _accessor.Write(0, ref header);
            for (int i = 0; i < _numBuckets; i++)
            {
                _accessor.Write(_bucketTableOffset + i * sizeof(int), 0);
            }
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

        int bucketIndex = (int)(HashUtils32.MurmurHash3_x86_32(Encoding.UTF8.GetBytes(key)) % _numBuckets);
        int bucketHeadOffset = _bucketTableOffset + bucketIndex * sizeof(int);

        _accessor.Read(bucketHeadOffset, out int currentEntryOffset);

        int offset = currentEntryOffset;
        while (offset != 0)
        {
            _accessor.Read(offset, out EntryHeader eh);
            // byte[] keyBytes = new byte[eh.SizeOfKey];
            // _accessor.ReadArray(offset + KeyOffset, keyBytes, 0, eh.SizeOfKey);
            // string existingKey = System.Text.Encoding.UTF8.GetString(keyBytes);

            offset = eh.Next;
        }

        _accessor.Read(0, out Header header);
        long newEntryOffset = header.BytesUsed;

        byte[] newKeyBytes = System.Text.Encoding.UTF8.GetBytes(key);
        byte[] newValueBytes = System.Text.Encoding.UTF8.GetBytes(value);


        _accessor.Write(newEntryOffset + NextOffset, currentEntryOffset); // point to previous head
        _accessor.Write(newEntryOffset + SizeOfKeyOffset, newKeyBytes.Length);
        _accessor.Write(newEntryOffset + SizeOfValueOffset, newValueBytes.Length);
        _accessor.WriteArray(newEntryOffset + KeyOffset, newKeyBytes, 0, newKeyBytes.Length);
        _accessor.WriteArray(newEntryOffset + KeyOffset + newKeyBytes.Length, newValueBytes, 0, newValueBytes.Length);

        // Update bucket head to new entry
        _accessor.Write(bucketHeadOffset, newEntryOffset);

        // Update header
        header.BytesUsed = newEntryOffset + KeyOffset + newKeyBytes.Length + newValueBytes.Length;
        _accessor.Write(0, ref header);
    }

    protected bool TryGetValueInternal(string key, out string value)
    {
        // ValidateVersionOfMmf();
        if (!(_accessor.CanRead || _accessor.CanWrite))
            throw new InvalidOperationException(
                "Internal: MMF accessor is does not have the required Read/Write permissions.");

        int bucketIndex = (int)(HashUtils32.MurmurHash3_x86_32(Encoding.UTF8.GetBytes(key)) % _numBuckets);
        int bucketHeadOffset = _bucketTableOffset + bucketIndex * sizeof(int);

        _accessor.Read(bucketHeadOffset, out int offset);

        while (offset != 0)
        {
            _accessor.Read(offset, out EntryHeader eh);

            byte[] keyBytes = new byte[eh.SizeOfKey];
            _accessor.ReadArray(offset + KeyOffset, keyBytes, 0, eh.SizeOfKey);
            string entryKey = System.Text.Encoding.UTF8.GetString(keyBytes);

            if (entryKey == key)
            {
                byte[] valueBytes = new byte[eh.SizeOfValue];
                _accessor.ReadArray(offset + KeyOffset + eh.SizeOfKey, valueBytes, 0, eh.SizeOfValue);
                value = System.Text.Encoding.UTF8.GetString(valueBytes);
                return true;
            }

            offset = eh.Next;
        }

        value = null;
        return false;
    }

    public System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, string>>
        GetEnumeratorInternal()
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

            yield return new System.Collections.Generic.KeyValuePair<string, string>(entryKey, value);

            if (eh.Next <= 0) // End of list
                yield break;

            currentPositionOffset = eh.Next;
        }
    }
}

// public static class HashUtils
// {
//     public static ulong MurmurHash3_x64_64(byte[] data, ulong seed = 0)
//     {
//         const ulong c1 = 0x87c37b91114253d5;
//         const ulong c2 = 0x4cf5ad432745937f;
//
//         ulong h1 = seed;
//         ulong h2 = seed;
//
//         int length = data.Length;
//         int remainder = length & 15;
//         int blocks = length >> 4;
//
//         // Body
//         for (int i = 0; i < blocks; i++)
//         {
//             int index = i << 4;
//
//             ulong k1 = BitConverter.ToUInt64(data, index);
//             ulong k2 = BitConverter.ToUInt64(data, index + 8);
//
//             k1 *= c1; k1 = Rotl64(k1, 31); k1 *= c2; h1 ^= k1;
//             h1 = Rotl64(h1, 27); h1 += h2; h1 = h1 * 5 + 0x52dce729;
//
//             k2 *= c2; k2 = Rotl64(k2, 33); k2 *= c1; h2 ^= k2;
//             h2 = Rotl64(h2, 31); h2 += h1; h2 = h2 * 5 + 0x38495ab5;
//         }
//
//         // Tail
//         ulong tk1 = 0;
//         ulong tk2 = 0;
//
//         switch (remainder)
//         {
//             case 15: tk2 ^= (ulong)data[length - 15] << 48; goto case 14;
//             case 14: tk2 ^= (ulong)data[length - 14] << 40; goto case 13;
//             case 13: tk2 ^= (ulong)data[length - 13] << 32; goto case 12;
//             case 12: tk2 ^= (ulong)data[length - 12] << 24; goto case 11;
//             case 11: tk2 ^= (ulong)data[length - 11] << 16; goto case 10;
//             case 10: tk2 ^= (ulong)data[length - 10] << 8; goto case 9;
//             case 9: tk2 ^= (ulong)data[length - 9]; tk2 *= c2; tk2 = Rotl64(tk2, 33); tk2 *= c1; h2 ^= tk2; break;
//             case 8: tk1 ^= (ulong)data[length - 8]; goto case 7;
//             case 7: tk1 ^= (ulong)data[length - 7] << 48; goto case 6;
//             case 6: tk1 ^= (ulong)data[length - 6] << 40; goto case 5;
//             case 5: tk1 ^= (ulong)data[length - 5] << 32; goto case 4;
//             case 4: tk1 ^= (ulong)data[length - 4] << 24; goto case 3;
//             case 3: tk1 ^= (ulong)data[length - 3] << 16; goto case 2;
//             case 2: tk1 ^= (ulong)data[length - 2] << 8; goto case 1;
//             case 1: tk1 ^= (ulong)data[length - 1]; tk1 *= c1; tk1 = Rotl64(tk1, 31); tk1 *= c2; h1 ^= tk1; break;
//         }
//
//         // Finalization
//         h1 ^= (ulong)length;
//         h2 ^= (ulong)length;
//
//         h1 += h2;
//         h2 += h1;
//
//         h1 = FMix(h1);
//         h2 = FMix(h2);
//
//         h1 += h2;
//
//         return h1; // 64-bit hash
//     }
//
//     private static ulong Rotl64(ulong x, int r) => (x << r) | (x >> (64 - r));
//
//     private static ulong FMix(ulong k)
//     {
//         k ^= k >> 33;
//         k *= 0xff51afd7ed558ccd;
//         k ^= k >> 33;
//         k *= 0xc4ceb9fe1a85ec53;
//         k ^= k >> 33;
//         return k;
//     }
// }