using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace EquipmentAccountingSystem
{
    public class EquipmentService
    {
        private string _connectionString;

        public EquipmentService(string connectionString)
        {
            _connectionString = connectionString;
        }

        // 1. Получить всё оборудование
        public DataTable GetAllEquipment()
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = @"
                    SELECT e.id, e.name, t.name as type, e.model, e.serial_number, 
                           l.name as location, s.name as status, e.installation_date
                    FROM equipment e
                    JOIN types t ON e.type_id = t.id
                    JOIN locations l ON e.location_id = l.id
                    JOIN statuses s ON e.status_id = s.id
                    ORDER BY e.name";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                adapter.Fill(table);
            }

            return table;
        }

        // 2. Добавить новое оборудование
        public string AddEquipment(string name, string type, string model, string serial,
                                  string location, string status, DateTime installDate)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Ошибка: Введите наименование";
            if (string.IsNullOrWhiteSpace(serial))
                return "Ошибка: Введите заводской номер";
            if (installDate > DateTime.Now)
                return "Ошибка: Дата ввода не может быть в будущем";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    int typeId = GetIdByName("types", type, connection);
                    int locationId = GetIdByName("locations", location, connection);
                    int statusId = GetIdByName("statuses", status, connection);

                    string query = @"
                        INSERT INTO equipment (name, type_id, model, serial_number, 
                                              location_id, status_id, installation_date)
                        VALUES (@name, @typeId, @model, @serial, @locationId, @statusId, @installDate)";

                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@typeId", typeId);
                    command.Parameters.AddWithValue("@model", model);
                    command.Parameters.AddWithValue("@serial", serial);
                    command.Parameters.AddWithValue("@locationId", locationId);
                    command.Parameters.AddWithValue("@statusId", statusId);
                    command.Parameters.AddWithValue("@installDate", installDate);

                    command.ExecuteNonQuery();
                    return "Оборудование успешно добавлено!";
                }
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }

        // 3. Удалить оборудование
        public string DeleteEquipment(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM equipment WHERE id = @id";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);

                    int rows = command.ExecuteNonQuery();
                    return rows > 0 ? "Оборудование удалено!" : "Оборудование не найдено";
                }
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
        // 4. Поиск оборудования
        public DataTable SearchEquipment(string searchText)
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = @"
                    SELECT e.id, e.name, t.name as type, e.model, e.serial_number, 
                           l.name as location, s.name as status, e.installation_date
                    FROM equipment e
                    JOIN types t ON e.type_id = t.id
                    JOIN locations l ON e.location_id = l.id
                    JOIN statuses s ON e.status_id = s.id
                    WHERE e.name LIKE @search OR e.model LIKE @search OR e.serial_number LIKE @search
                    ORDER BY e.name";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@search", $"%{searchText}%");
                adapter.Fill(table);
            }

            return table;
        }

        // 5. Загрузить справочник
        public DataTable GetReference(string tableName)
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(_connectionString))
            {
                string query = $"SELECT id, name FROM {tableName} ORDER BY name";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                adapter.Fill(table);
            }

            return table;
        }

        // Вспомогательный метод
        private int GetIdByName(string tableName, string name, MySqlConnection connection)
        {
            string query = $"SELECT id FROM {tableName} WHERE name = @name";
            MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);

            object result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}