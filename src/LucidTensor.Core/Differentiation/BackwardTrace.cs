namespace LucidTensor.Core;

/// <summary>Snapshot of a single tensor node captured during reverse-mode differentiation.</summary>
public sealed record TensorNodeSnapshot(
    int Id,
    string OperationName,
    bool IsLeaf,
    int[] Shape,
    float[] Values,
    float[]? Gradients,
    int[] InputIds);

/// <summary>Execution trace of forward values and backward gradients before graph release.</summary>
public sealed record BackwardTrace(IReadOnlyList<TensorNodeSnapshot> Nodes);