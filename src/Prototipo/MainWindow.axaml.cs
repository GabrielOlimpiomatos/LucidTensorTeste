using Avalonia.Controls;
using Avalonia.Input;
using Prototipo.Models;
using Prototipo.ViewModels;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace Prototipo;

public partial class MainWindow : Window
{
    private readonly Grafico grafico = new Grafico();
    private void atualizarGrafico(IEnumerable<Ponto> pontos)
    {
        double[] xs = grafico.ObterX(pontos);
        double[] ys = grafico.ObterY(pontos);

        GraficoPlot.Plot.Clear();
        iniciarGrafico();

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

        //atualiza o grafico toda vez que adicionar um elemento Ponto
        vm.Pontos.CollectionChanged += (_,_) => atualizarGrafico(vm.Pontos);

    }
   
}
