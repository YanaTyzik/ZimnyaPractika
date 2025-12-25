using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    public class ValidationResult
    {
        public bool IsValid { get; }
        public string ErrorMessage { get; }

        // Приватный конструктор
        private ValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        // Фабричный метод для успешной валидации
        public static ValidationResult Success()
        {
            return new ValidationResult(true, null);
        }

        // Фабричный метод для ошибки валидации
        public static ValidationResult Error(string message)
        {
            return new ValidationResult(false, message);
        }
    }
}
