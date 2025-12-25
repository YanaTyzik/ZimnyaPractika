using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    public class EquipmentService
    {
        private readonly EquipmentRepository _repository;
        private readonly EquipmentValidator _validator;

        public EquipmentService(string connectionString)
        {
            _repository = new EquipmentRepository(connectionString);
            _validator = new EquipmentValidator();
        }

        // Получить всё оборудование
        public DataTable GetAllEquipment()
        {
            return _repository.GetAllEquipment();
        }

        // Добавить новое оборудование
        public OperationResult AddNewEquipment(string name, string type, string model, string serial,
                                              string location, string status, DateTime installDate)
        {
            // Простая валидация
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Error("Введите наименование оборудования");

            if (string.IsNullOrWhiteSpace(serial))
                return OperationResult.Error("Введите заводской номер");

            if (installDate > DateTime.Now)
                return OperationResult.Error("Дата ввода не может быть в будущем");
            try
            {
                int newId = _repository.AddEquipment(name, type, model, serial, location, status, installDate);
                return OperationResult.Success("Оборудование добавлено!", newId);
            }
            catch (Exception ex)
            {
                return OperationResult.Error($"Ошибка: {ex.Message}");
            }
        }

        // Удалить оборудование
        public OperationResult DeleteEquipment(int id)
        {
            try
            {
                bool success = _repository.DeleteEquipment(id);
                return success ?
                    OperationResult.Success("Оборудование удалено") :
                    OperationResult.Error("Оборудование не найдено");
            }
            catch (Exception ex)
            {
                return OperationResult.Error($"Ошибка: {ex.Message}");
            }
        }
        // Поиск
        public DataTable SearchEquipment(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetAllEquipment();

            return _repository.SearchEquipment(searchText);
        }

        // Получить справочник
        public DataTable GetReference(string tableName)
        {
            return _repository.GetReferenceTable(tableName);
        }
    }
}