using System.Text.Json;
using LucidTensor.IO.Interfaces;
using LucidTensor.IO.Models;

namespace LucidTensor.IO.Serializers;

public sealed class JsonNetworkSerializer : INetworkSerializer
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    public async Task SaveAsync(NetworkState network, string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(network);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using FileStream stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, network, SerializerOptions, cancellationToken);
    }

    public async Task<NetworkState?> LoadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return null;
        }

        await using FileStream stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<NetworkState>(stream, cancellationToken: cancellationToken);
    }

    public async Task<bool> IsValidAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return false;
        }

        try
        {
            await using FileStream stream = File.OpenRead(filePath);
            NetworkState? state = await JsonSerializer.DeserializeAsync<NetworkState>(
                stream,
                cancellationToken: cancellationToken);

            return state is { Layers.Count: > 0 }
                   && state.Layers.All(layer => layer.NeuronCount > 0);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}