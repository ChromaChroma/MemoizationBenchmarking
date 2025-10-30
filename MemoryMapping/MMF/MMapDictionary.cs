// using System;
// using System.Buffers.Binary;
// using System.IO;
// using System.IO.MemoryMappedFiles;
// using System.Runtime.InteropServices;
// using System.Text;
// using System.Threading;
//
// public sealed class MMapDictionary : IDisposable
// {
//     const int HeaderSize = 64;
//     const int BucketSize = 16;
//
//     struct Bucket
//     {
//         public byte Tag;       // 1
//         public byte Status;    // 0=empty,1=occ,2=tomb
//         public ushort Pad;     // align
//         public uint HashHi;    // 4
//         public ulong DataOff;  // 8
//     }
//     
//     readonly MemoryMappedFile _indexMmf, _dataMmf;
//     readonly MemoryMappedViewAccessor _indexAcc, _dataAcc;
//     readonly long _bucketCount;
//     readonly Mutex _global; // simple correctness first
//     long _dataEnd;          // append pointer (persist/restore this in a control header in real code)
//
//     public MMapDictionary(string dir, long bucketCount = 1 << 22 /* ~4M buckets */)
//     {
//         Directory.CreateDirectory(dir);
//         var indexPath = Path.Combine(dir, "index.mmf");
//         var dataPath  = Path.Combine(dir, "data.mmf");
//
//         _bucketCount = bucketCount;
//
//         // Size files
//         using (var fs = new FileStream(indexPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
//         {
//             long size = HeaderSize + bucketCount * BucketSize;
//             if (fs.Length < size) fs.SetLength(size);
//         }
//         using (var fs = new FileStream(dataPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
//         {
//             if (fs.Length == 0) fs.SetLength(1 << 26); // 64MB to start; grow as needed
//             _dataEnd = fs.Length; // simplistic; persist real end elsewhere
//         }
//
//         _indexMmf = MemoryMappedFile.CreateFromFile(indexPath, FileMode.Open, "kv_index");
//         _dataMmf  = MemoryMappedFile.CreateFromFile(dataPath,  FileMode.Open, "kv_data");
//
//         _indexAcc = _indexMmf.CreateViewAccessor(0, HeaderSize + bucketCount * BucketSize, MemoryMappedFileAccess.ReadWrite);
//         _dataAcc  = _dataMmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.ReadWrite);
//
//         _global = new Mutex(false, "kv_global_mutex");
//     }
//
//     static ulong Hash64(ReadOnlySpan<byte> data)
//     {
//         // Placeholder: replace with a real xxHash64/Murmur3 impl. For now use built-in (not great).
//         return (ulong)System.HashCode.Combine(data.Length, 1469598103934665603L);
//     }
//
//     public void Put(string key, string value)
//     {
//         var k = Encoding.UTF8.GetBytes(key);
//         var v = Encoding.UTF8.GetBytes(value);
//         ulong h = Hash64(k);
//         byte tag = (byte)h;
//         uint hashHi = (uint)(h >> 32);
//
//         // Append record
//         _global.WaitOne();
//         try
//         {
//             long off = Align8(_dataEnd);
//             int headerBytes = 4 + 2 + 2 + 8 + 8 + 4 + 4; // totalLen..crc32
//             int totalLen = headerBytes + k.Length + v.Length;
//
//             EnsureDataCapacity(off + totalLen);
//
//             // Write header
//             int p = 0;
//             Span<byte> buf = stackalloc byte[headerBytes];
//             BinaryPrimitives.WriteUInt32LittleEndian(buf.Slice(p,4), (uint)totalLen); p += 4;
//             BinaryPrimitives.WriteUInt16LittleEndian(buf.Slice(p,2), (ushort)k.Length); p += 2;
//             BinaryPrimitives.WriteUInt16LittleEndian(buf.Slice(p,2), (ushort)v.Length); p += 2;
//             BinaryPrimitives.WriteUInt64LittleEndian(buf.Slice(p,8), h); p += 8;
//             BinaryPrimitives.WriteUInt64LittleEndian(buf.Slice(p,8), 0UL); p += 8; // nextOffset
//             BinaryPrimitives.WriteUInt32LittleEndian(buf.Slice(p,4), 1u); p += 4;   // flags=live
//             BinaryPrimitives.WriteUInt32LittleEndian(buf.Slice(p,4), 0u); p += 4;   // crc32 (skip)
//
//             _dataAcc.WriteArray(off, buf.ToArray(), 0, headerBytes);
//             _dataAcc.WriteArray(off + headerBytes, k, 0, k.Length);
//             _dataAcc.WriteArray(off + headerBytes + k.Length, v, 0, v.Length);
//
//             _dataEnd = off + totalLen;
//
//             // Publish to index
//             long idx = (long)(h % (ulong)_bucketCount);
//             for (long step = 0; step < _bucketCount; step++)
//             {
//                 long pos = HeaderSize + ((idx + step) % _bucketCount) * BucketSize;
//                 byte status = _indexAcc.ReadByte(pos + 1);
//                 if (status == 0 || status == 2)
//                 {
//                     // Empty or tombstone → claim
//                     _indexAcc.Write(pos + 0, tag);
//                     _indexAcc.Write(pos + 1, (byte)1); // occupied
//                     _indexAcc.Write(pos + 2, (ushort)0);
//                     _indexAcc.Write(pos + 4, hashHi);
//                     _indexAcc.Write(pos + 8, (ulong)off);
//                     return;
//                 }
//                 // If occupied and same hash fingerprint, check key and possibly update:
//                 byte t = _indexAcc.ReadByte(pos + 0);
//                 uint hh = _indexAcc.ReadUInt32(pos + 4);
//                 if (t == tag && hh == hashHi)
//                 {
//                     ulong existingOff = _indexAcc.ReadUInt64(pos + 8);
//                     if (KeyEquals(existingOff, k))
//                     {
//                         _indexAcc.Write(pos + 8, (ulong)off); // overwrite pointer
//                         return;
//                     }
//                 }
//             }
//             throw new InvalidOperationException("Hashtable full; needs resize.");
//         }
//         finally { _global.ReleaseMutex(); }
//     }
//
//     public bool TryGet(string key, out string value)
//     {
//         var k = Encoding.UTF8.GetBytes(key);
//         ulong h = Hash64(k);
//         byte tag = (byte)h;
//         uint hashHi = (uint)(h >> 32);
//
//         long idx = (long)(h % (ulong)_bucketCount);
//         for (long step = 0; step < _bucketCount; step++)
//         {
//             long pos = HeaderSize + ((idx + step) % _bucketCount) * BucketSize;
//             byte status = _indexAcc.ReadByte(pos + 1);
//             if (status == 0) break; // empty → stop probe
//             if (status == 1)
//             {
//                 if (_indexAcc.ReadByte(pos + 0) == tag && _indexAcc.ReadUInt32(pos + 4) == hashHi)
//                 {
//                     ulong off = _indexAcc.ReadUInt64(pos + 8);
//                     if (KeyEquals(off, k))
//                     {
//                         value = ReadValue(off);
//                         return true;
//                     }
//                 }
//             }
//         }
//         value = default!;
//         return false;
//     }
//
//     public bool Delete(string key)
//     {
//         var k = Encoding.UTF8.GetBytes(key);
//         ulong h = Hash64(k);
//         byte tag = (byte)h;
//         uint hashHi = (uint)(h >> 32);
//
//         _global.WaitOne();
//         try
//         {
//             long idx = (long)(h % (ulong)_bucketCount);
//             for (long step = 0; step < _bucketCount; step++)
//             {
//                 long pos = HeaderSize + ((idx + step) % _bucketCount) * BucketSize;
//                 byte status = _indexAcc.ReadByte(pos + 1);
//                 if (status == 0) break;
//                 if (status == 1 &&
//                     _indexAcc.ReadByte(pos + 0) == tag &&
//                     _indexAcc.ReadUInt32(pos + 4) == hashHi)
//                 {
//                     ulong off = _indexAcc.ReadUInt64(pos + 8);
//                     if (KeyEquals(off, k))
//                     {
//                         _indexAcc.Write(pos + 1, (byte)2); // tombstone
//                         return true;
//                     }
//                 }
//             }
//             return false;
//         }
//         finally { _global.ReleaseMutex(); }
//     }
//
//     bool KeyEquals(ulong off, ReadOnlySpan<byte> k)
//     {
//         int keyLen = _dataAcc.ReadInt16((long)off + 4);
//         if (keyLen != k.Length) return false;
//         int headerBytes = 4 + 2 + 2 + 8 + 8 + 4 + 4;
//         byte[] buf = new byte[keyLen];
//         _dataAcc.ReadArray((long)off + headerBytes, buf, 0, keyLen);
//         return new ReadOnlySpan<byte>(buf).SequenceEqual(k);
//     }
//
//     string ReadValue(ulong off)
//     {
//         int keyLen = _dataAcc.ReadInt16((long)off + 4);
//         int valLen = _dataAcc.ReadInt16((long)off + 6);
//         int headerBytes = 4 + 2 + 2 + 8 + 8 + 4 + 4;
//         long vpos = (long)off + headerBytes + keyLen;
//         byte[] buf = new byte[valLen];
//         _dataAcc.ReadArray(vpos, buf, 0, valLen);
//         return Encoding.UTF8.GetString(buf);
//     }
//
//     static long Align8(long x) => (x + 7) & ~7L;
//
//     void EnsureDataCapacity(long need)
//     {
//         // Very naive grower for demo purposes
//         if (need <= _dataAcc.Capacity) return;
//         long newCap = Math.Max(need, _dataAcc.Capacity * 2);
//         _dataAcc.Dispose();
//         // Resize backing file
//         using var fs = File.Open(Path.Combine(AppContext.BaseDirectory, "data.mmf"),
//                                  FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
//         fs.SetLength(newCap);
//         // Remap view
//         // (In real code, keep paths; here simplified)
//     }
//
//     public void Dispose()
//     {
//         _indexAcc?.Dispose();
//         _dataAcc?.Dispose();
//         _indexMmf?.Dispose();
//         _dataMmf?.Dispose();
//         _global?.Dispose();
//     }
// }
