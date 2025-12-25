using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    // Валидатор для проверки корректности данных оборудования
    public class EquipmentValidator
    {
        // Проверяет название оборудования
        public ValidationResult ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ValidationResult.Error("Наименование оборудования не может быть пустым.");

            if (name.Length > 200)
                return ValidationResult.Error("Наименование слишком длинное (макс. 200 символов).");

            return ValidationResult.Success();
        }
        public ValidationResult ValidateSerialNumber(string serial)
        {
            if (string.IsNullOrWhiteSpace(serial))
                return ValidationResult.Error("Заводской номер не может быть пустым.");

            if (serial.Length > 100)
                return ValidationResult.Error("Заводской номер слишком длинный (макс. 100 символов).");

            return ValidationResult.Success();
        }

      
        // Проверяет все обязательные поля
        public ValidationResult ValidateRequiredFields(Equipment equipment)
        {
            var nameResult = ValidateName(equipment.Name);
            if (!nameResult.IsValid)
                return nameResult;

            var serialResult = ValidateSerialNumber(equipment.SerialNumber);
            if (!serialResult.IsValid)
                return serialResult;

            if (string.IsNullOrWhiteSpace(equipment.Type))
                return ValidationResult.Error("Тип оборудования должен быть выбран.");

            if (string.IsNullOrWhiteSpace(equipment.Location))
                return ValidationResult.Error("Место установки должно быть выбрано.");

            if (string.IsNullOrWhiteSpace(equipment.Status))
                return ValidationResult.Error("Статус должен быть выбран.");

            return ValidationResult.Success();
        }

        // Проверяет дату ввода в эксплуатацию
        public ValidationResult ValidateInstallationDate(DateTime date)
        {
            if (date > DateTime.Now)
                return ValidationResult.Error("Дата ввода не может быть в будущем.");

            return ValidationResult.Success();
        }
    }
}
