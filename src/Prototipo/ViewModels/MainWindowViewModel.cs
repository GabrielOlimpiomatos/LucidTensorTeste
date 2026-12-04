using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Prototipo.Models;
using Prototipo.Validators;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace Prototipo.ViewModels;


//Integracao entre as variaveis do front-end com back-end 

public partial class MainWindowViewModel : ObservableValidator
{
    // Gera a propriedade observável, ativa a validação automática
    // e verifica se o valor informado é um número decimal válido.
    //[ObservableProperty]
    //[NotifyDataErrorInfo]
    //[Double]

    //Caixa de texto ponto X
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    public string pontoX = "0";

    //Caixa de texto ponto Y
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    public string pontoY = "0";

    //Caixa de texto epocas 
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Integer]
    public string epocas = "100";

    //Caixa de texto taxa de aprendizagem
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Double]
    public string taxaAprendizagem = "0.1";

    //Slider velocidade
    [ObservableProperty]
    public double velocidade = 0.5;

    //Lista de pontos
    public ObservableCollection<Ponto> Pontos { get; set; } = new();

    
    //Botao Adicionar Ponto
    [RelayCommand] 
    public void adicionarPonto()
    {
        ValidateProperty(PontoX, nameof(PontoX));
        ValidateProperty(PontoY, nameof(PontoY));
        if (GetErrors(nameof(PontoX)).Any() || GetErrors(nameof(PontoY)).Any())
            return;

        double x = double.Parse(pontoX.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        double y = double.Parse(pontoY.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

        PontoX = "0";
        PontoY = "0";

        if (Pontos.Any(p => p.X == x && p.Y == y))
        {
            Debug.WriteLine("Esse ponto já foi adicionado.");
            return;
        }

        Pontos.Add(new Ponto(x, y));
    }

    [ObservableProperty]
    private string mensagemErro = "";

    //Botao Treinar
    [RelayCommand]
    public void treinar()
    {
        ValidateAllProperties();
        if (HasErrors)
        {
            MensagemErro = "Preencha todos os campos \ncorretamente.";
            return;
        }
        MensagemErro = "";

        foreach (Ponto ponto in Pontos)
        {
            Debug.WriteLine(FormattableString.Invariant($"Ponto: ({ponto.X}, {ponto.Y})"));
        }
    }

    //Botao Parar
    [RelayCommand]
    public void parar() 
    { 
        
    }


}