using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LucidTensor.UI.Models;
using LucidTensor.UI.Services;
using LucidTensor.UI.Validators;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace LucidTensor.UI.ViewModels;

public partial class MainWindowViewModel : ObservableValidator
{
    private readonly TrainingService _trainingService = new();
    private CancellationTokenSource? _trainingCts;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    private string pontoX = "0";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    private string pontoY = "0";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Integer]
    private string epocas = "100";

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    private string taxaAprendizagem = "0.1";

    // Matches Styles1.axaml Slider.velocidade (Minimum="0", Maximum="100")
    [ObservableProperty]
    private double velocidade = 50;

    [ObservableProperty]
    private string mensagemErro = "";

    [ObservableProperty]
    private int epocaAtual;

    [ObservableProperty]
    private string statusTreinamento = "Aguardando início.";

    [ObservableProperty]
    private string statusRede = "Modelo: Linear1d\ny = w·x + b";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AdicionarPontoCommand))]
    [NotifyCanExecuteChangedFor(nameof(TreinarCommand))]
    [NotifyCanExecuteChangedFor(nameof(PararCommand))]
    private bool isTraining;

    public ObservableCollection<Ponto> Pontos { get; } = new();

    public double[]? LinhaXs { get; private set; }
    public double[]? LinhaYs { get; private set; }

    public event Action? GraficoAtualizado;

    private bool CanEditarOuTreinar() => !IsTraining;
    private bool CanParar() => IsTraining;

    [RelayCommand(CanExecute = nameof(CanEditarOuTreinar))]
    public void AdicionarPonto()
    {
        ValidateProperty(PontoX, nameof(PontoX));
        ValidateProperty(PontoY, nameof(PontoY));
        if (GetErrors(nameof(PontoX)).Any() || GetErrors(nameof(PontoY)).Any())
            return;

        double x = double.Parse(PontoX.Replace(',', '.'), CultureInfo.InvariantCulture);
        double y = double.Parse(PontoY.Replace(',', '.'), CultureInfo.InvariantCulture);

        PontoX = "0";
        PontoY = "0";

        if (Pontos.Any(p => p.X == x && p.Y == y))
        {
            Debug.WriteLine("Esse ponto já foi adicionado.");
            return;
        }

        Pontos.Add(new Ponto(x, y));
    }

    [RelayCommand(CanExecute = nameof(CanEditarOuTreinar))]
    public async Task Treinar()
    {
        ValidateAllProperties();
        if (HasErrors)
        {
            MensagemErro = "Preencha todos os campos\ncorretamente.";
            return;
        }

        if (Pontos.Count == 0)
        {
            MensagemErro = "Adicione ao menos um ponto.";
            return;
        }

        int epochs = int.Parse(Epocas, CultureInfo.InvariantCulture);
        float learningRate = float.Parse(TaxaAprendizagem.Replace(',', '.'), CultureInfo.InvariantCulture);

        if (epochs <= 0)
        {
            MensagemErro = "Épocas deve ser maior que zero.";
            return;
        }

        if (!float.IsFinite(learningRate) || learningRate <= 0f)
        {
            MensagemErro = "Taxa de aprendizagem deve ser maior que zero.";
            return;
        }

        MensagemErro = "";
        EpocaAtual = 0;
        LinhaXs = null;
        LinhaYs = null;
        GraficoAtualizado?.Invoke();

        using var cts = new CancellationTokenSource();
        _trainingCts = cts;
        IsTraining = true;
        StatusTreinamento = "Treinando...";

        var progress = new Progress<TrainingSnapshot>(snapshot =>
        {
            EpocaAtual = snapshot.Epoch;
            StatusTreinamento = $"Época: {snapshot.Epoch}/{epochs}\nPerda (MSE): {snapshot.Loss:F6}";
            StatusRede = $"Modelo: Linear1d\nw = {snapshot.Weight:F4}\nb = {snapshot.Bias:F4}\ny = {snapshot.Weight:F4}x + {snapshot.Bias:F4}";
            LinhaXs = snapshot.LineXs;
            LinhaYs = snapshot.LineYs;
            GraficoAtualizado?.Invoke();
        });

        try
        {
            await _trainingService.TrainAsync(
                Pontos.ToArray(),
                epochs,
                learningRate,
                () => Velocidade,
                progress,
                cts.Token);
        }
        catch (OperationCanceledException)
        {
            StatusTreinamento = $"Interrompido na época {EpocaAtual}.";
        }
        catch (Exception ex)
        {
            MensagemErro = ex.Message;
            StatusTreinamento = "Treinamento falhou.";
        }
        finally
        {
            _trainingCts = null;
            IsTraining = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanParar))]
    public void Parar()
    {
        _trainingCts?.Cancel();
    }

    private readonly DatasetService _datasetService = new();

    public async Task CarregarCsvAsync(string filePath)
    {
        try
        {
            MensagemErro = "";

            // 1 entrada (X) e 1 saída (Y), compatível com Ponto(x, y) e Linear1d
            var amostras = await _datasetService.LoadCsvAsync(
                filePath,
                inputCount: 1,
                targetCount: 1,
                hasHeader: true);

            Pontos.Clear();
            LinhaXs = null;
            LinhaYs = null;

            foreach (var amostra in amostras)
            {
                double x = amostra.Inputs[0];
                double y = amostra.Targets[0];

                if (!Pontos.Any(p => p.X == x && p.Y == y))
                {
                    Pontos.Add(new Ponto(x, y));
                }
            }
            if (Pontos.Count == 0)
{
    MensagemErro = "O arquivo CSV está vazio ou não possui pontos válidos.";
}

            GraficoAtualizado?.Invoke();
            StatusTreinamento = $"{Pontos.Count} pontos carregados do CSV.";
        }
        catch (Exception ex)
        {
            MensagemErro = $"Erro ao ler CSV: {ex.Message}";
        }
    }
}
