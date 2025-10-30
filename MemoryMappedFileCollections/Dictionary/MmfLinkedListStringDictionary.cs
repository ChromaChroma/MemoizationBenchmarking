using System.Collections;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Threading;

namespace MemoryMappedFileCollections.Dictionary;

public class MmfLinkedListStringDictionary : MmfLinkedListStringDictionaryBase, IEnumerable<KeyValuePair<string, string>>
{
    private const int DefaultByteDataCapacity = 1024 * 1024; 

    public MmfLinkedListStringDictionary(string name,
        MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite,
        string memFile = "Memoization.data",
        string memPath = @"c:\.StrykerData",
        int byteDataCapacity = DefaultByteDataCapacity)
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
    
    public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
    {
        return GetEnumeratorInternal();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}