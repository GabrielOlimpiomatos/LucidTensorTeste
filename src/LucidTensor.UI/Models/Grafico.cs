
using System.Collections.Generic;
using System.Linq;

namespace LucidTensor.UI.Models;
public class Grafico
{
    public double[] ObterX(IEnumerable<Ponto> pontos)
    {
        return pontos.Select(p => p.X).ToArray();
    }
    public double[] ObterY(IEnumerable<Ponto> pontos)
    {
        return pontos.Select(p => p.Y).ToArray();
    }

}
