using LucidTensor.IO.Interfaces;
using LucidTensor.IO.Loaders;
using LucidTensor.IO.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LucidTensor.UI.Services;

public sealed class DatasetService
{
    public async Task<IReadOnlyList<DatasetSample>> LoadCsvAsync(
        string filePath,
        int inputCount,
        int targetCount = 1,
        bool hasHeader = true,
        CancellationToken cancellationToken = default)
    {
        IDatasetLoader<DatasetSample> loader = new CsvDatasetLoader(
            inputCount: inputCount,
            targetCount: targetCount,
            hasHeader: hasHeader);

        List<DatasetSample> samples = [];

        await foreach (DatasetSample sample in loader.LoadDataAsync(filePath, cancellationToken))
        {
            samples.Add(sample);
        }

        return samples;
    }
}