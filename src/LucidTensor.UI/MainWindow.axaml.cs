using Avalonia.Controls;
using LucidTensor.UI.Models;
using LucidTensor.UI.ViewModels;
using System.Collections.Generic;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;


namespace LucidTensor.UI;

public partial class MainWindow : Window
{
    private readonly Grafico grafico = new Grafico();

    private void atualizarGrafico(IEnumerable<Ponto> pontos, double[]? linhaXs = null, double[]? linhaYs = null)
    {
        double[] xs = grafico.ObterX(pontos);
        double[] ys = grafico.ObterY(pontos);

        GraficoPlot.Plot.Clear();
        iniciarGrafico();

        if (linhaXs is { Length: >= 2 } && linhaYs is { Length: >= 2 })
        {
            var linha = GraficoPlot.Plot.Add.ScatterLine(linhaXs, linhaYs);
            linha.LineWidth = 2;
        }

        if (xs.Length > 0)
            GraficoPlot.Plot.Add.ScatterPoints(xs, ys);

        GraficoPlot.Refresh();
    }

    private void iniciarGrafico()
    {
        var eixoX = GraficoPlot.Plot.Add.HorizontalLine(0);
        eixoX.Color = ScottPlot.Colors.Black;

        var eixoY = GraficoPlot.Plot.Add.VerticalLine(0);
        eixoY.Color = ScottPlot.Colors.Black;

        GraficoPlot.Plot.XLabel("X");
        GraficoPlot.Plot.YLabel("Y");

        GraficoPlot.Plot.Axes.SetLimits(
            left: -2,
            right: 18,
            bottom: -4,
            top: 16
        );
    }

    public MainWindow()
    {
        InitializeComponent();
        iniciarGrafico();
        var vm = new MainWindowViewModel();
        DataContext = vm;

        // Atualiza o grafico quando a lista de pontos ou a linha do modelo mudar.
        vm.Pontos.CollectionChanged += (_, _) => atualizarGrafico(vm.Pontos, vm.LinhaXs, vm.LinhaYs);
        vm.GraficoAtualizado += () => atualizarGrafico(vm.Pontos, vm.LinhaXs, vm.LinhaYs);
    }

    public async void OnCarregarCsvClick(object? sender, RoutedEventArgs e){
        if(DataContext is not MainWindowViewModel viewModel){
            return;
        }

        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions{
            Title = "Selecionar dataset CSV",
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("Arquivos CSV"){ Patterns = ["*.csv"]}]
        });

        if (files.Count == 0){
            return;
        }

        string? filePath = files[0].TryGetLocalPath();
        if(!string.IsNullOrWhiteSpace(filePath)){
            await viewModel.CarregarCsvAsync(filePath);
        }

    }
}
