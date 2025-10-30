using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading;
using MemoryMappedFileCollections.List;
using Newtonsoft.Json;

using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

namespace MemoryMapping;

internal class Program
{
    const string MapName = "SharedObjectsMMF";
    const string MutexName = "SharedObjectsMutex";
    const int MapSize = 64 * 1024; // 64 KB MMF

    // Offsets in MMF header
    const int OffsetObjectCount = 0;
    const int OffsetNextFreeKey = 4;
    const int OffsetNextFreeValue = 8;
    const int OffsetNextFreeRef = 12;
    
    const int OffsetKeyReferences = 16;
    const int OffsetKeys = 408;
    const int OffsetValues = 1000;
    
    const int MaxObjects = 100; // max number of entries in index table
    const int IndexEntrySize = 8; // int Offset + int Length

    struct IndexEntry
    {
        public int Offset;
        public int Length;
    }

    public static void AddObject<T>(MemoryMappedFile mmf, Mutex mutex, T obj)
    {
        mutex.WaitOne();
        try
        {
            using var accessor = mmf.CreateViewAccessor(0, MapSize);

            // Read header
            int count = accessor.ReadInt32(OffsetObjectCount);
            int nextFree = accessor.ReadInt32(OffsetNextFreeKey);

            if (count >= MaxObjects)
                throw new Exception("Index table full");

            // Serialize object
            string json = JsonConvert.SerializeObject(obj);
            byte[] data = Encoding.UTF8.GetBytes(json);

            if (nextFree + data.Length > MapSize)
                throw new Exception("Not enough memory in MMF");

            // Write object bytes
            accessor.WriteArray(nextFree, data, 0, data.Length);

            // Write index entry
            int entryOffset = OffsetKeyReferences + count * IndexEntrySize;
            accessor.Write(entryOffset, nextFree); // Offset
            accessor.Write(entryOffset + 4, data.Length); // Length

            // Update header
            accessor.Write(OffsetObjectCount, count + 1);
            accessor.Write(OffsetNextFreeKey, nextFree + data.Length);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    public static bool StoreObjectJson<T>(MemoryMappedFile mmf, Mutex mutex, string key, T obj)
    {
        mutex.WaitOne();
        try
        {
            using var accessor = mmf.CreateViewAccessor(0, MapSize);
            // Read header
            int count = accessor.ReadInt32(OffsetObjectCount);
            int nextFreeKeyRef = accessor.ReadInt32(OffsetNextFreeRef);
            int nextFreeKey = accessor.ReadInt32(OffsetNextFreeKey);
            int nextFreeValue = accessor.ReadInt32(OffsetNextFreeValue);
            int slots = (OffsetKeys - OffsetKeyReferences) / sizeof(int);

            // Serialize object
            string json = JsonConvert.SerializeObject(obj);
            byte[] data = Encoding.UTF8.GetBytes(json);
            var jsonSize = data.Length;
            
            //Store json |data| @ nextFreeValue
            accessor.WriteArray(nextFreeValue, data, 0, data.Length);
            
            //Store  value ref |nextFreeValue |json size| key | @ nextFreeKey
            byte[] keyData = Encoding.UTF8.GetBytes(key);
            var keySize = keyData.Length;
            accessor.Write(nextFreeKey, nextFreeValue);
            accessor.Write(nextFreeKey + 4, jsonSize);
            accessor.WriteArray(nextFreeKey + 8, keyData, 0, keyData.Length);
            
            //store key ref   | nextFreeKey | key Size | @ nextFreeKeyRef
            accessor.Write(nextFreeKeyRef, nextFreeKey);
            accessor.Write(nextFreeKeyRef + 4, keySize);
            
            // Update offset value for next: ref, key and value
            accessor.Write(OffsetNextFreeRef, nextFreeKeyRef + 2 * sizeof(int));
            accessor.Write(OffsetNextFreeKey, nextFreeKey + 2 * sizeof(int) + keySize);
            accessor.Write(OffsetNextFreeValue, nextFreeKey + jsonSize);
            
            // if (nextFree + data.Length > MapSize)
            //     throw new Exception("Not enough memory in MMF");
            //
            // // Write object bytes
            // accessor.WriteArray(nextFree, data, 0, data.Length);
            //
            // // Write index entry
            // int entryOffset = OffsetKeyReferences + count * IndexEntrySize;
            // accessor.Write(entryOffset, nextFree); // Offset
            // accessor.Write(entryOffset + 4, data.Length); // Length
            //
            // // Update header
;            // accessor.Write(OffsetObjectCount, count + 1);
            // accessor.Write(OffsetNextFreeKey, nextFree + data.Length);
            return true;
        }
        finally
        {
            mutex.ReleaseMutex();
        }

        return false;
    }

    public static bool GetObjectJson(MemoryMappedFile mmf, Mutex mutex, string key, out string value)
    {
        using var accessor = mmf.CreateViewAccessor(0, MapSize);

        // Read header
        int count = accessor.ReadInt32(OffsetObjectCount);
        int nextFree = accessor.ReadInt32(OffsetNextFreeKey);
        // int nextFreeValue = accessor.ReadInt32(OffsetNextFreeValue);
        // int nextFreeRef = accessor.ReadInt32(OffsetNextFreeRef);
        int slots = (OffsetKeys - OffsetKeyReferences) / sizeof(int);
        
        // first int (4bytes) is key offset, second int (4 bytes) is key size
        
        
        
        // |  int (4 bytes)  | int (4 bytes)              | ...
        // |    key Offset   |   key Size bit or bytes?   | ...
        int[] buffer = new int[slots];
        accessor.ReadArray(OffsetKeyReferences, buffer, 0, slots);
        // Trim unassigned offsets (0)
        // List<int> keyRefOffsets = buffer.TakeWhile(v => v < OffsetKeys).ToList();
        
        // |  int (4 bytes)  | int (4 bytes)          | string (undefined length) |
        // |  Value Offset   | Value Size in bytes    |            Key            |
        for (var i = 0; i < buffer.Length; i += 2)
        {
            if (buffer[i] == 0) break;
            
            byte[] keyBytes = new byte[2 + buffer[i+1]]; // 2 sizeof(int) bytes + sizeof(key string)
            accessor.ReadArray(buffer[i], keyBytes, 0, keyBytes.Length );
            var k = Encoding.UTF8.GetString( keyBytes.Skip( 2*sizeof(int) ).ToArray() );
            if (key == k)
            {
                // Found the key, now read the value
                var valueOffset = BitConverter.ToInt32(keyBytes, 0);
                var valueSize = BitConverter.ToInt32(keyBytes, 4);
                
                byte[] valueBytes = new byte[valueSize];
                accessor.ReadArray(valueOffset, valueBytes, 0, valueSize);
                value = Encoding.UTF8.GetString(valueBytes);
                return true;
            }
        }

        value = null;
        return false;
    } 


    class RollingAverage
    {
        private readonly Queue<double> values = new();
        private readonly int capacity;
        private double sum = 0;

        public RollingAverage(int capacity = 100)
        {
            this.capacity = capacity;
        }

        public void Add(double value)
        {
            values.Enqueue(value);
            sum += value;

            if (values.Count > capacity)
                sum -= values.Dequeue();
        }

        public double Average => values.Count == 0 ? 0 : sum / values.Count;
    }
    
    static double ElapsedNanoseconds(Stopwatch sw)
    {
        return (double)sw.ElapsedTicks / Stopwatch.Frequency * 1_000_000_000;
    }
    
    // static void LoadReferencedAssemblies(List<Assembly> assemblies)
    // {
    //     var toProcess = assemblies.ToList();
    //
    //     while (toProcess.Count > 0)
    //     {
    //         var asm = toProcess[0];
    //         toProcess.RemoveAt(0);
    //
    //         foreach (var reference in asm.GetReferencedAssemblies())
    //         {
    //             // Skip if already loaded
    //             if (AppDomain.CurrentDomain.GetAssemblies().Any(a => a.FullName == reference.FullName))
    //                 continue;
    //
    //             try
    //             {
    //                 var loaded = Assembly.Load(reference);
    //                 if (!loaded.IsDynamic && !assemblies.Contains(loaded))
    //                 {
    //                     assemblies.Add(loaded);
    //                     toProcess.Add(loaded);
    //                 }
    //             }
    //             catch
    //             {
    //                 // skip assemblies that fail to load
    //             }
    //         }
    //     }
    // }
    
    
    static void AddTypesFromAssembly(Assembly asm, HashSet<Type> allTypes)
    {
        try
        {
            foreach (var t in asm.GetTypes())
                allTypes.Add(t);
        }
        catch (ReflectionTypeLoadException ex)
        {
            foreach (var t in ex.Types.Where(t => t != null))
                allTypes.Add(t);
        }
    }
    public static void Main(string[] args)
    {
        // IEnumerable<int> xs = new int[] {1, 2, 3};
        // Console.WriteLine(JsonSerializer.Serialize(xs));




        // string memFile = "Memoization.data";
        // string memFile2 = "IsSerializableType.data";
        // string memPath = @"c:\.StrykerData";
        //
        // string filePath = $@"{memPath}\{memFile}";
        // string filePath2 = $@"{memPath}\{memFile2}";
        // // long capacity = 1024 * 1024; // 1 MB
        //
        // Directory.CreateDirectory(memPath);
        // if (File.Exists(filePath))
        // {
        //     File.Delete(filePath);
        // }
        // if (File.Exists(filePath2))
        // {
        //     File.Delete(filePath2);
        // }



        //
        // // var allTypes = new HashSet<Type>();
        //
        // // 1. Get your project assembly
        // var projectAssembly = Assembly.GetExecutingAssembly();
        // AddTypesFromAssembly(projectAssembly, allTypes);
        //
        // // 2. Get assemblies directly referenced by your project
        // foreach (var reference in projectAssembly.GetReferencedAssemblies())
        // {
        //     try
        //     {
        //         var asm = Assembly.Load(reference);
        //         if (!asm.IsDynamic) // skip emitted/dynamic assemblies
        //             AddTypesFromAssembly(asm, allTypes);
        //     }
        //     catch
        //     {
        //         // ignore assemblies that fail to load
        //     }
        // }
        //
        // Console.WriteLine($"Types in project + 1-level referenced assemblies:");
        // foreach (var t in allTypes.OrderBy(t => t.FullName))
        //     Console.WriteLine(t.FullName);
        //
        // Console.WriteLine($"\nTotal types found: {allTypes.Count}");
        //
        //
        // var sw = new Stopwatch();
        // sw.Start();
        // sw.Stop();
        //
        // var x = ElapsedNanoseconds(sw);

        //
        //
        // MmfLinkedListStringDictionary simpleDictionary = new MmfLinkedListStringDictionary("SimpleStringListExample");
        // var avg = new RollingAverage(100);
        // var avgAdd = new RollingAverage(100);
        // var sw = new Stopwatch();
        //
        // var d = new Dictionary<string, string>();
        //
        //
        // int i = 0;
        // while (true)
        // {
        //     
        //     // Console.WriteLine("Waiting in loop");
        //     // Console.ReadLine();
        //     var k = i.ToString();
        //     
        //     sw.Start();
        //     simpleDictionary.Add(k, "_x_");
        //     // d.Add(k, "_x_");
        //     sw.Stop();
        //     
        //     avgAdd.Add(ElapsedNanoseconds(sw));
        //     // Console.WriteLine($"[{i}\t] [RollingAverage:{avgAdd.Average:F0}\t] [ElapsedMS:{sw.ElapsedMilliseconds}\t] ADD \t ");
        //     
        //     sw.Restart();
        //     bool foundx = simpleDictionary.TryGetValue(k, out string valuex);
        //     sw.Stop();
        //     
        //     avg.Add(ElapsedNanoseconds(sw));
        //     Console.WriteLine($"[{i}\t] [RollingAverage:{avg.Average:F0}\t] [ElapsedMS:{sw.ElapsedMilliseconds}\t] {k} ?= {foundx} : {valuex})\t ");
        //
        //     // if (i % 100 == 0)
        //     // {
        //     //     Console.WriteLine($"[{i}\t] [RollingAverage:{avg.Average:F0}\t] [ElapsedMS:{sw.ElapsedMilliseconds}\t] {k} ?= {foundx} : {valuex})\t ");
        //     // }
        //     
        //     i++;
        //     if (i >= 100) break;
        // }






        // Console.WriteLine("Started MemoryMappedFile example...");
        // var mmfArray = new MMFPrimitiveArray<int>(16, "mmfArrayIntTest");
        // Console.WriteLine("mffarray loaded");
        //
        // // mmfArray.Add(2, 33);
        // mmfArray.Add(11);
        // var v = mmfArray.Get(0);
        // Console.WriteLine(v);
        //
        // mmfArray[2] = 44;
        // int[] x = new int[mmfArray.Capacity];
        // mmfArray.CopyTo(x, 0);
        // Console.WriteLine(string.Join(",", x));




        // var a = new MmfPrimitivePrimitiveArray<int>(16, "mmfArrayIntTest");
        // a[0] = 2;
        // var x = a[0];
        // var y = a.Get(0);
        // Console.WriteLine($"a[0] = {x}, a.Get(0) = {y}");
        // var l = new List<int>();
        // var xx = l[0];




        // var list = new MMFPrimitiveList<int>("MMFIntListMultipleTest");
        // list.Add(100);
        // Console.WriteLine("Added 100 to MMFIntListMultipleTest, and press ENTER to continue.");
        // Console.ReadLine();
        //
        // int i = 0;
        // while (true)
        // {
        //     Console.WriteLine("Waiting in loop, press ENTER to add another 100 + index");
        //     Console.ReadLine();
        //     
        //     Console.WriteLine($"List Length: {list.Length}");
        //     list.Add(100 + i);
        //     i++;
        //     Console.WriteLine($"List Length (after): {list.Length}");
        //
        // }
        //



        //
        // Console.WriteLine("MMFLIST");
        // var pl = new MMFPrimitiveList<int>("mmfListIntTest");
        // Console.WriteLine("MMFLIST Made");
        //
        // Console.WriteLine($"Length: {pl.Length}");
        // pl.Add(1);
        // Console.WriteLine($"Length After: {pl.Length}");
        // Console.WriteLine($"Value: {pl.Get(0)}");
        // pl.Add(2);
        // pl.Add(1);
        // Console.WriteLine($"Length After: {pl.Length}");
        // Console.WriteLine($"Value: {pl.Get(0)}");
        //
        // Console.WriteLine($"Values: {pl.Get(0)}, {pl.Get(1)}, {pl.Get(2)}");
        // // Console.WriteLine($"Err index: {pl.Get(3)}");
        //
        // Console.WriteLine($" ==== ==== ");
        //
        //
        // Console.WriteLine($"Contains 1: {pl.Contains(1)}");
        // Console.WriteLine($"Contains 6: {pl.Contains(6)}");
        //
        // var copyArray = new int[32]; // at least big enough
        // pl.CopyTo(copyArray, 0);
        // pl.Remove(1);
        //
        // Console.WriteLine($"Original: ");
        // Console.WriteLine($"Length After: {pl.Length}");
        // Console.WriteLine($"Value 0: {pl.Get(0)}");
        // Console.WriteLine($"Value 1: {pl.Get(1)}");
        //
        // Console.WriteLine($"    vs.    ");
        // Console.WriteLine($"Copy: ");
        // Console.WriteLine($"Length After: {copyArray.TakeWhile(i => i!= 0).Count()}");
        // Console.WriteLine($"Value 0: {copyArray[0]}");
        // Console.WriteLine($"Value 1: {copyArray[1]}");
        //
        // pl.Clear();
        // Console.WriteLine($"Length After Clear(): {pl.Length}");
        //
        //
        // Console.WriteLine($" ==== ==== ");
        //
        // pl.Add(3);
        // pl.Add(4);
        // pl.Add(5);
        // pl.Add(6);
        //
        // Console.WriteLine($"IndexOf 4 (should be 1): {pl.IndexOf(4)}");
        // pl.Insert(1, 9);
        // Console.WriteLine($"IndexOf 9 (should be 1): {pl.IndexOf(9)}");
        // Console.WriteLine($"pl[1] (should be 9): {pl[1]}");
        // pl[1] = 8;
        // Console.WriteLine($"pl[1] (should be 8): {pl[1]}");
        // pl.RemoveAt(1);
        // Console.WriteLine($"pl[1] (should be 4): {pl[1]}");
        //
        //





        // using MemoryMappedFile mmf = MemoryMappedFile.CreateOrOpen(MapName, MapSize, MemoryMappedFileAccess.ReadWrite);
        // using var mutex = new Mutex(false, MutexName);
        //
        //
        // using (var accessor = mmf.CreateViewAccessor(0, MapSize))
        // {
        //     // Initialize header
        //     accessor.Write(OffsetObjectCount, 0);
        //     accessor.Write(OffsetNextFreeKey, OffsetKeys);
        //     accessor.Write(OffsetNextFreeValue, OffsetValues);
        //     accessor.Write(OffsetNextFreeRef, OffsetKeyReferences);
        // }
        //
        // // Example objects to store
        // var obj1 = new Person { Name = "Alice", Age = 30 };
        // var obj2 = new Person { Name = "Bob", Age = 25 };
        //
        // // Write objects into MMF
        // // AddObject(mmf, mutex, obj1);
        // // AddObject(mmf, mutex, obj2);
        //
        // Console.WriteLine(obj1.ToString());
        // StoreObjectJson(mmf, mutex, "key1", obj1);
        // GetObjectJson(mmf, mutex, "key1", out var value1);
        // Console.WriteLine($"Retrieved value for key1: {value1}");
        //
        // Console.WriteLine("Objects written to shared memory.");














        // using (MemoryMappedFile mmf =
        //        MemoryMappedFile.CreateNew("testmap", 1024 * 1024, MemoryMappedFileAccess.CopyOnWrite))
        // {
        //     bool mutexCreated;
        //     Mutex mutex = new Mutex(true, "testmapmutex", out mutexCreated);
        //     using (MemoryMappedViewStream stream = mmf.CreateViewStream(0))
        //     {
        //         BinaryWriter writer = new BinaryWriter(stream);
        //         writer.Write(1);
        //     }
        //     mutex.ReleaseMutex();
        //     
        //     
        //     
        //     
        //
        //     Console.WriteLine("Start Process B and press ENTER to continue.");
        //     Console.ReadLine();
        //
        //     Console.WriteLine("Start Process C and press ENTER to continue.");
        //     Console.ReadLine();
        //
        //     mutex.WaitOne();
        //     using (MemoryMappedViewStream stream = mmf.CreateViewStream())
        //     {
        //         BinaryReader reader = new BinaryReader(stream);
        //         Console.WriteLine("Process A says: {0}", reader.ReadBoolean());
        //         Console.WriteLine("Process B says: {0}", reader.ReadBoolean());
        //         Console.WriteLine("Process C says: {0}", reader.ReadBoolean());
        //     }
        //
        //     mutex.ReleaseMutex();
        // }
    }
}