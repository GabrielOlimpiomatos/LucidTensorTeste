using System;
using System.Collections.Generic;
using System.Text;

namespace LucidTensor.UI.Models;
public class Ponto
{
    public double X { get; set; }
    public double Y { get; set; }

    public Ponto(double x, double y)
    {
        X = x;
        Y = y;
    }
}
