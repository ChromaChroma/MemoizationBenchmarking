namespace MemoryMappedFileCollections.Dictionary;

public interface IMmfDictionary<K, V> 
{
    public void Add(K key, V value);
    public bool TryGetValue(K key, out V value);
}