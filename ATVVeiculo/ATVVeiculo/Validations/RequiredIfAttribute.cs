using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ATVVeiculo.Validations
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string _propertyName;
        private readonly int _minValue;

        public RequiredIfAttribute(string propertyName, int minValue)
        {
            _propertyName = propertyName;
            _minValue = minValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_propertyName);
            if (property == null)
                return new ValidationResult($"Propriedade {_propertyName} não encontrada.");

            var propertyValue = property.GetValue(validationContext.ObjectInstance, null);

            if (propertyValue != null && int.TryParse(propertyValue.ToString(), out int ano))
            {
                if (ano > _minValue && value == null)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}