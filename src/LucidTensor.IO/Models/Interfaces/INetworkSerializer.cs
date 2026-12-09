using LucidTensor.IO.Models;

namespace LucidTensor.IO.Interfaces;

public interface INetworkSerializer
{
    Task SaveAsync(NetworkState network, string filePath, CancellationToken cancellationToken = default);
    Task<NetworkState?> LoadAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> IsValidAsync(string filePath, CancellationToken cancellationToken = default);
}