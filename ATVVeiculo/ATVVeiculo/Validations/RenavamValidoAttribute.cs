using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ATVVeiculo.Validations
{
    public class RenavamValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            var renavam = value.ToString();
            if (renavam.Length != 11)
                return new ValidationResult(ErrorMessage);

            // Validação do dígito verificador
            int soma = 0;
            int[] pesos = { 2, 3, 4, 5, 6, 7, 8, 9 };

            var numeros = renavam.Substring(0, 10).Reverse().ToArray();

            for (int i = 0; i < numeros.Length; i++)
            {
                soma += (numeros[i] - '0') * pesos[i % 8];
            }

            int digito = (soma * 10) % 11;
            if (digito == 10) digito = 0;

            if (digito != (renavam[10] - '0'))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}