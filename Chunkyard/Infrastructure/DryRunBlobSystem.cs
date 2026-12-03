namespace Chunkyard.Infrastructure;

/// <summary>
/// An <see cref="IBlobSystem"/> decorator that doesn't retrieve or store data.
/// </summary>
public sealed class DryRunBlobSystem : IBlobSystem
{
    private readonly IBlobSystem _blobSystem;

    public DryRunBlobSystem(IBlobSystem blobSystem)
    {
        _blobSystem = blobSystem;
    }

    public Blob[] ListBlobs()
    {
        return _blobSystem.ListBlobs();
    }

    public Stream OpenRead(string blobName)
    {
        return Stream.Null;
    }

    public Blob? GetBlob(string blobName)
    {
        return _blobSystem.GetBlob(blobName);
    }

    public void Write(Blob blob, Action<Stream> write)
    {
        write(Stream.Null);
    }
}
