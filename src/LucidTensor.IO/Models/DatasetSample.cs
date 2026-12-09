namespace LucidTensor.IO.Models;

public sealed record DatasetSample
{
    public required double[] Inputs { get; init; }
    public required double[] Targets { get; init; }
}