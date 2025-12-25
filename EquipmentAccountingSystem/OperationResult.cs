using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    public class OperationResult
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public object Data { get; }

        // Приватный конструктор
        private OperationResult(bool isSuccess, string message, object data)
        {
            IsSuccess = isSuccess;
            Message = message;
            Data = data;
        }

        // Фабричный метод для успешной операции
        public static OperationResult Success(string message = "Операция выполнена успешно", object data = null)
        {
            return new OperationResult(true, message, data);
        }

        // Фабричный метод для ошибки
        public static OperationResult Error(string message)
        {
            return new OperationResult(false, message, null);
        }
    }
}
