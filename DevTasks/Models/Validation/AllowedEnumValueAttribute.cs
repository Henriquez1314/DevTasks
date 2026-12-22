using System.ComponentModel.DataAnnotations;

namespace DevTasks.Models.Validation
{
    /// <summary>
    /// Valida que el valor recibido corresponda a un miembro válido del enum indicado.
    /// Evita que se almacenen enteros arbitrarios enviados desde la API o los formularios.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public sealed class AllowedEnumValueAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public AllowedEnumValueAttribute(Type enumType)
        {
            _enumType = enumType ?? throw new ArgumentNullException(nameof(enumType));
            if (!_enumType.IsEnum)
            {
                throw new ArgumentException("El tipo indicado debe ser un enum.", nameof(enumType));
            }
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            string[]? memberNames = string.IsNullOrEmpty(validationContext.MemberName)
                ? null
                : new[] { validationContext.MemberName };

            if (value is string text)
            {
                if (Enum.TryParse(_enumType, text, ignoreCase: true, out var parsed) &&
                    Enum.IsDefined(_enumType, parsed))
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult($"El valor '{text}' no es válido para {_enumType.Name}.", memberNames);
            }

            if (Enum.IsDefined(_enumType, value))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult($"El valor '{value}' no es válido para {_enumType.Name}.", memberNames);
        }
    }
}
