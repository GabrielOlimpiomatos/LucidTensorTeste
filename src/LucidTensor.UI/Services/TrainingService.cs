using LucidTensor.Core;
using LucidTensor.UI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LucidTensor.UI.Services;

public sealed record TrainingSnapshot(
    int Epoch,
    float Loss, 
    float Weight,
    float Bias, 
    double[] LineXs, 
    double[] LineYs );


public sealed class TrainingService{
    public Task TrainAsync(
        IReadOnlyList<Ponto> pontos,
        int epochs,
        float learningRate,
        Func<double> getSpeed,
        IProgress<TrainingSnapshot> progress,
        CancellationToken cancellationToken){

           var samples = pontos.Select(p => (Input: Tensor.Scalar((float)p.X), Target: Tensor.Scalar((float)p.Y))).ToArray();

            double[] lineXs = [-2.0,18.0];
            return Task.Run(async()=>
            {
                var model = new Linear1d();
                var optimizer = new Sgd(model.Parameters(),learningRate);

                for (int epoch = 1; epoch <= epochs; epoch++){
                    cancellationToken.ThrowIfCancellationRequested();
                    optimizer.ZeroGrad();

                    Tensor? totalSquaredError = null;
                    foreach (var(input,target)in samples)
                    {
                        var error = model.Forward(input)-target;
                        var squaredError = error.Square();

                        totalSquaredError = totalSquaredError is null ?
                        squaredError:
                        totalSquaredError + squaredError;
                    }
                    var loss = 0.5f * (totalSquaredError! / samples.Length);
                    var lossValue = loss.Item();

                    if (!float.IsFinite(lossValue))
                        throw new InvalidOperationException("Training diverged (NaN/Infinity). Lower the learning rate");

                        loss.Backward();
                        optimizer.Step();

                        double[] lineYs;
                using (Autograd.NoGrad())
                {
                    lineYs =
                    [
                        model.Forward(Tensor.Scalar((float)lineXs[0])).Item(),
                        model.Forward(Tensor.Scalar((float)lineXs[1])).Item()
                    ];
                }

                // 4. Send plain numbers back to the UI thread
                progress.Report(new TrainingSnapshot(
                    Epoch: epoch,
                    Loss: lossValue,
                    Weight: model.Weight.Item(),
                    Bias: model.Bias.Item(),
                    LineXs: lineXs,
                    LineYs: lineYs));

                // 5. Pace epochs using the Slider (0 = slow, 100 = fast)
                var speed = Math.Clamp(getSpeed(), 0.0, 100.0);
                var delayMs = (int)Math.Round((100.0 - speed) * 3.0);
                if (delayMs > 0)
                    await Task.Delay(delayMs, cancellationToken);
            }
        }, cancellationToken);
    }
}