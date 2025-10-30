using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Threading;
// using MemoryMappedFileCollections.Dictionary;
using MemoryMappedFileCollections.MMFCollections;
// using System.Text.Json;
namespace MemoryMapping2;

internal class Program
{
    
    // private static bool TrySerialize(object obj, out string serializedJson)
    // {
    //     serializedJson = null;
    //
    //     var serializabilityFound =
    //         IsSerializableTypeDict.TryGetValue(obj.GetType().FullName, out string isSerializable);
    //     if (serializabilityFound)
    //     {
    //         var serializable = bool.Parse(isSerializable);
    //         if (serializable)
    //         {
    //             try
    //             {
    //                 serializedJson = DoSerialize(obj);
    //                 return true;
    //             }
    //             catch
    //             {
    //                 return false;
    //             }
    //         }
    //
    //         return false;
    //     }
    //
    //     try
    //     {
    //         serializedJson = DoSerialize(obj);
    //         IsSerializableTypeDict.Add(obj.GetType().FullName, true.ToString());
    //         return true;
    //     }
    //     catch
    //     {
    //         IsSerializableTypeDict.Add(obj.GetType().FullName, false.ToString());
    //         return false;
    //     }
    //     "serializabilityStored: False; isSerializable: ; " +
    //         "isSuccessfull: False; value: null; " +
    //         "msg: FullName: \u003C\u003EF{00000010}\u00603[[System.Int32, System.Private.CoreLib, Version=8.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e],[System.Int32, System.Private.CoreLib, Version=8.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e],[System.Int32, System.Private.CoreLib, Version=8.0.0.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e]]; serializabilityFound: True
    // }
    public static void Main(string[] args)
    {

        // string memFile = "Memoization.data";
        // string memPath = @"c:\.StrykerData";
        //
        // string filePath = $@"{memPath}\{memFile}";
        // // long capacity = 1024 * 1024; // 1 MB
        //
        // Directory.CreateDirectory(memPath);
        // if (File.Exists(filePath))
        // {
        //     File.Delete(filePath);
        // }
        //
        //
        
        Console.WriteLine(typeof(int));
        
        // System.Text. JsonSerializer.Serialize(obj, obj?.GetType(), Options);

        var serializabilityStored = true;
        // IsSerializableTypeDict
        //     .TryGetValue(typeof(T).FullName, out string isSerializable);
        // !(typeof(int).IsInterface || typeof(int).IsAbstract) && serializabilityStored &&
        //     bool.Parse(isSerializable);
        
        MmfLinkedListStringDictionary simpleDictionary = new MmfLinkedListStringDictionary("SimpleStringListExample");
        simpleDictionary.Add("Hello", "World");
        Console.WriteLine("simpleDictionary add done");
        simpleDictionary.Add("Hello2", "World2");
        Console.WriteLine("simpleDictionary add done");
        
        bool found = simpleDictionary.TryGetValue("Hello", out string value);
        Console.WriteLine($"Found Hello: {found}, value: {value}");
        bool found2 = simpleDictionary.TryGetValue("Hello2", out string value2);
        Console.WriteLine($"Found Hello: {found2}, value: {value2}");
        bool found3 = simpleDictionary.TryGetValue("NotThere", out string value3);
        Console.WriteLine($"Found NotThere: {found3}, value: {value3}");
        
        // foreach (var s in simpleDictionary)
        // {
        //     Console.WriteLine($"DictMMF values: {s.Key}, {s.Value}");
        // }
        var ids = new List<string>();
        while (true)
        {
            Console.WriteLine("Waiting in loop");
            Console.ReadLine();
            var idv = Guid.NewGuid().ToString();
            simpleDictionary.Add(idv, "ValueVal");
            ids.Add(idv);
            foreach (var id in ids)
            {
                bool foundVal = simpleDictionary.TryGetValue(id, out var v);
                var str = foundVal ? v : "NOT FOUND";
                Console.WriteLine($"DictMMF values: {id}, {str}");
            }
            // foreach (var s in simpleDictionary)
            // {
            //     Console.WriteLine($"DictMMF values: {s.Key}, {s.Value}");
            // }
            Console.WriteLine("simpleDictionary add done (new bytes used: [" + simpleDictionary.GetBytesUsed() + "])");
            
            // var k = new Random().Next().ToString();
            // simpleDictionary.Add(k, "WorldRandom");
            // bool foundx = simpleDictionary.TryGetValue(k, out string valuex);
            // Console.WriteLine($"Found {k}: {foundx}, value: {valuex}");
        }

        
        
        
        
        
        
        
        
        // var list = new MMFPrimitiveList<int>("MMFIntListMultipleTest");
        // list.Add(200);
        // Console.WriteLine("Added 200 to MMFIntListMultipleTest, and press ENTER to continue.");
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

    }
}