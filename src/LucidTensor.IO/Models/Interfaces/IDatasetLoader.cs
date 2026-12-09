namespace LucidTensor.IO.Interfaces;
public interface IDatasetLoader<out TSample>
{
    IAsyncEnumerable<TSample> LoadDataAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}