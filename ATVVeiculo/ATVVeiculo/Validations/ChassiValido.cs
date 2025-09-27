using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ATVVeiculo.Validations
{
    public class ChassiValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null) return new ValidationResult(ErrorMessage);

            // Remove espaços e converte para maiúsculo
            var chassi = value.ToString().Replace(" ", "").ToUpper();

            // Verifica tamanho
            if (chassi.Length != 17)
                return new ValidationResult(ErrorMessage);

            // Verifica caracteres inválidos (I, O, Q)
            if (chassi.Any(c => c == 'I' || c == 'O' || c == 'Q'))
                return new ValidationResult(ErrorMessage);

            // Verifica se só tem letras/números
            if (!chassi.All(char.IsLetterOrDigit))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}