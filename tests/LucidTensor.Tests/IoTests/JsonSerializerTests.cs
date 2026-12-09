using LucidTensor.IO.Models;
using LucidTensor.IO.Serializers;
using Xunit;

namespace LucidTensor.Tests.IoTests;

public sealed class JsonSerializerTests : IDisposable
{
    private readonly string _tempDir;
    private readonly JsonNetworkSerializer _serializer = new();

    public JsonSerializerTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"lucidtensor_tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    private string GetTempFile(string name) => Path.Combine(_tempDir, name);

    [Fact]
    public async Task SaveAndLoadAsync_PreservesNetworkState()
    {
        string filePath = GetTempFile("adaline.json");
        var original = new NetworkState
        {
            Name = "Adaline_2D",
            Layers =
            [
                new LayerState
                {
                    InputCount = 2,
                    NeuronCount = 1,
                    ActivationFunction = "Linear",
                    WeightShape = [2],
                    Weights = [2.0f, -3.0f],
                    Biases = [0.5f]
                }
            ]
        };

        await _serializer.SaveAsync(original, filePath);
        NetworkState? loaded = await _serializer.LoadAsync(filePath);

        Assert.NotNull(loaded);
        Assert.Equal(original.Name, loaded.Name);
        Assert.Single(loaded.Layers);
        Assert.Equal(original.Layers[0].Weights, loaded.Layers[0].Weights);
        Assert.Equal(original.Layers[0].Biases, loaded.Layers[0].Biases);
    }

    [Fact]
    public async Task LoadAsync_ReturnsNull_WhenFileDoesNotExist()
    {
        NetworkState? loaded = await _serializer.LoadAsync(GetTempFile("inexistente.json"));
        Assert.Null(loaded);
    }

    [Fact]
    public async Task IsValidAsync_ReturnsTrue_ForValidNetworkFile()
    {
        string filePath = GetTempFile("valida.json");
        var network = new NetworkState
        {
            Name = "Linear1d",
            Layers = [new LayerState { InputCount = 1, NeuronCount = 1, Weights = [0.1f], Biases = [0.1f] }]
        };

        await _serializer.SaveAsync(network, filePath);

        Assert.True(await _serializer.IsValidAsync(filePath));
    }

    [Fact]
    public async Task IsValidAsync_ReturnsFalse_ForCorruptedJson()
    {
        string filePath = GetTempFile("corrompido.json");
        await File.WriteAllTextAsync(filePath, "{ json_invalido ");

        Assert.False(await _serializer.IsValidAsync(filePath));
    }

    [Fact]
    public async Task IsValidAsync_ReturnsFalse_WhenLayersListIsEmpty()
    {
        string filePath = GetTempFile("sem_camadas.json");
        await _serializer.SaveAsync(new NetworkState { Name = "Vazia", Layers = [] }, filePath);

        Assert.False(await _serializer.IsValidAsync(filePath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}