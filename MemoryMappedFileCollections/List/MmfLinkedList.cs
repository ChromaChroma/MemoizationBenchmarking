// using System.IO.MemoryMappedFiles;
// using MemoryMappedFileCollections.Dictionary;
//
// namespace MemoryMappedFileCollections.List;
//
// public class MmfLinkedList<TKey, TValue> : MmfLinkedListStringDictionaryBase
// {
//     public MmfLinkedList(string name, MemoryMappedFileAccess access = MemoryMappedFileAccess.ReadWrite) : base(name, access)
//     { 
//     }
//
//     public void Add(TKey key, TValue value)
//     {
//         using (new MutexLock(Mutex)) ;
//         string keyValue = key.ToString();
//         string valueValue = value.ToString();
//         AddInternal(keyValue, valueValue);
//     }
//
//     // public bool TryGetValue(TKey key, out TValue value)
//     // {
//     //     using (new MutexLock(_mutex)) ;
//     //     return TryGetValueInternal(key, out value);
//     // }
//     
// }