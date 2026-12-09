using LucidTensor.IO.Loaders;
using LucidTensor.IO.Models;
using Xunit;

namespace LucidTensor.Tests.IoTests;

public sealed class CsvDatasetLoaderTests : IDisposable
{
    private readonly string _tempDir;

    public CsvDatasetLoaderTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"lucidtensor_csv_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    private string GetTempFile(string name) => Path.Combine(_tempDir, name);

    [Fact]
    public async Task LoadDataAsync_ReadsSamplesWithHeader_Correctly()
    {
        string filePath = GetTempFile("adaline.csv");
        await File.WriteAllTextAsync(filePath, "x1,x2,y\n0,0,0.5\n1,0,2.5\n0,1,-2.5\n1,1,-0.5\n");

        var loader = new CsvDatasetLoader(inputCount: 2, targetCount: 1, hasHeader: true);
        var samples = new List<DatasetSample>();

        await foreach (DatasetSample sample in loader.LoadDataAsync(filePath))
        {
            samples.Add(sample);
        }

        Assert.Equal(4, samples.Count);
        Assert.Equal([1.0, 0.0], samples[1].Inputs);
        Assert.Equal([2.5], samples[1].Targets);
    }

    [Fact]
    public async Task LoadDataAsync_ReadsSamplesWithoutHeader_Correctly()
    {
        string filePath = GetTempFile("sem_cabecalho.csv");
        await File.WriteAllTextAsync(filePath, "1.0,3.1\n2.0,4.9\n");

        var loader = new CsvDatasetLoader(inputCount: 1, targetCount: 1, hasHeader: false);
        var samples = new List<DatasetSample>();

        await foreach (DatasetSample sample in loader.LoadDataAsync(filePath))
        {
            samples.Add(sample);
        }

        Assert.Equal(2, samples.Count);
        Assert.Equal([2.0], samples[1].Inputs);
        Assert.Equal([4.9], samples[1].Targets);
    }

    [Fact]
    public async Task LoadDataAsync_ThrowsFormatException_WhenColumnCountIsInvalid()
    {
        string filePath = GetTempFile("colunas_erradas.csv");
        await File.WriteAllTextAsync(filePath, "x1,x2,y\n0.0,1.0\n");

        var loader = new CsvDatasetLoader(inputCount: 2, targetCount: 1, hasHeader: true);

        await Assert.ThrowsAsync<FormatException>(async () =>
        {
            await foreach (DatasetSample _ in loader.LoadDataAsync(filePath))
            {
            }
        });
    }

    [Fact]
    public async Task LoadDataAsync_ThrowsFileNotFoundException_WhenFileDoesNotExist()
    {
        var loader = new CsvDatasetLoader(inputCount: 1, targetCount: 1);

        await Assert.ThrowsAsync<FileNotFoundException>(async () =>
        {
            await foreach (DatasetSample _ in loader.LoadDataAsync(GetTempFile("nao_existe.csv")))
            {
            }
        });
    }

    [Fact]
    public async Task LoadDataAsync_StopsImmediately_WhenCancellationIsRequested()
    {
        string filePath = GetTempFile("grande.csv");
        IEnumerable<string> lines = Enumerable.Range(1, 100).Select(i => $"{i},{i * 2}");
        await File.WriteAllLinesAsync(filePath, lines);

        var loader = new CsvDatasetLoader(inputCount: 1, targetCount: 1, hasHeader: false);
        using var cts = new CancellationTokenSource();
        int readCount = 0;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (DatasetSample _ in loader.LoadDataAsync(filePath, cts.Token))
            {
                readCount++;
                if (readCount == 5)
                {
                    cts.Cancel();
                }
            }
        });

        Assert.Equal(5, readCount);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }
}