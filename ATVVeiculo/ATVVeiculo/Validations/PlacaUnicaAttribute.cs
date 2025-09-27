using System.ComponentModel.DataAnnotations;
using System.Linq;
using ATVVeiculo.Controllers;
using ATVVeiculo.Models;

public class PlacaUnicaAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var veiculo = (VeiculoViewModel)validationContext.ObjectInstance;

        // Ignora validação se estiver editando
        if (veiculo.IsEdit)
            return ValidationResult.Success;

        if (value == null)
            return new ValidationResult(ErrorMessage);

        string placa = value.ToString().ToUpper();

        var veiculos = VeiculosController.Veiculos; // lista pública do controller

        bool existe = veiculos.Any(v => v.Placa.ToUpper() == placa);

        if (existe)
            return new ValidationResult(ErrorMessage);

        return ValidationResult.Success;
    }
}