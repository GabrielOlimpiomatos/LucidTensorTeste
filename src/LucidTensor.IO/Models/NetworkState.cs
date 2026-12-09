namespace LucidTensor.IO.Models;

public sealed record NetworkState
{
    public string Name { get; init; } = string.Empty;
    public IReadOnlyList<LayerState> Layers { get; init; } = [];
}

public sealed record LayerState
{
    public int InputCount { get; init; }
    public int NeuronCount { get; init; }
    public string ActivationFunction { get; init; } = "Linear";
    public int[] WeightShape { get; init; } = [];
    public float[] Weights { get; init; } = [];
    public float[] Biases { get; init; } = [];
}