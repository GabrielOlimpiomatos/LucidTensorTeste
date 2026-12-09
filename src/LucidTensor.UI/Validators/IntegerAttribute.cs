using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace LucidTensor.UI.Validators;


public class IntegerAttribute : ValidationAttribute
{
    public IntegerAttribute()
    {
        ErrorMessage = "Digite um número inteiro válido.";
    }
    public override bool IsValid(object? value)
    {
        if (value is not string texto || string.IsNullOrWhiteSpace(texto))
            return false;
        return int.TryParse(texto, out _);
    }
}
