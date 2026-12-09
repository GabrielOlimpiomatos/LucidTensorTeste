using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace LucidTensor.UI.Validators;

public class DoubleAttribute : ValidationAttribute
{
    public DoubleAttribute()
    {
        ErrorMessage = "Digite um número válido.";
    }
    public override bool IsValid(object? value)
    {
        
        if (value is not string texto || string.IsNullOrWhiteSpace(texto))
            return false;

        texto = texto.Replace(',', '.');

        return double.TryParse(
            texto,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out _
        );
    }
}