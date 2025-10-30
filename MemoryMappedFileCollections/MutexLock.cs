using System;
using System.Threading;

namespace MemoryMappedFileCollections;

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