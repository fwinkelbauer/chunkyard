namespace Chunkyard.Core;

/// <summary>
/// Describes metadata of a binary data blob.
/// </summary>
public sealed record Blob(string Name, DateTime LastWriteTimeUtc);
