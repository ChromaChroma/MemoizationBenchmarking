using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace MemoryMappedFileCollections;

public abstract class VersionManagedMmfDataStructure
{
    [StructLayout(LayoutKind.Sequential)]
    private struct ControlMapHeaderMinimal
    {
        public uint Magic; // sanity check
        public int CurrentMapId; // active MMF id
        public int Version; // optional: can help clients detect updates
        public int DataCapacity; // optional: can help clients detect updates
    }

    private readonly string _baseName; // base name of normal MMF
    private readonly int _baseDataCapacity;
    private readonly MemoryMappedFile _controlMmf;
    private readonly MemoryMappedViewAccessor _controlAccessor;

    protected VersionManagedMmfDataStructure(string baseName, int baseDataCapacity)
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
    
    protected int GetNewestDataCapacity()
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