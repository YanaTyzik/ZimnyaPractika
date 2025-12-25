using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    public class EquipmentRepository
    {
        private readonly string _connectionString;

        public EquipmentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // 1. Главный метод: получает всё оборудование (для загрузки таблицы)
        public DataTable GetAllEquipment()
        {
            var table = new DataTable();

            using (var connection = new MySqlConnection(_connectionString))
            {
                string query = @"
                    SELECT e.id, e.name, t.name as type, e.model, e.serial_number, 
                           l.name as location, s.name as status, e.installation_date
                    FROM equipment e
                    JOIN types t ON e.type_id = t.id
                    JOIN locations l ON e.location_id = l.id
                    JOIN statuses s ON e.status_id = s.id
                    ORDER BY e.name";

                var adapter = new MySqlDataAdapter(query, connection);
                adapter.Fill(table);
            }

            return table;
        }
        // 2. Добавление нового оборудования
        public int AddEquipment(string name, string type, string model, string serial,
                               string location, string status, DateTime installDate)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                // Получаем ID из справочников
                int typeId = GetIdByName("types", type, connection);
                int locationId = GetIdByName("locations", location, connection);
                int statusId = GetIdByName("statuses", status, connection);

                string query = @"
                    INSERT INTO equipment (name, type_id, model, serial_number, 
                                          location_id, status_id, installation_date)
                    VALUES (@name, @typeId, @model, @serial, @locationId, @statusId, @installDate);
                    SELECT LAST_INSERT_ID();";

                var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@typeId", typeId);
                command.Parameters.AddWithValue("@model", model);
                command.Parameters.AddWithValue("@serial", serial);
                command.Parameters.AddWithValue("@locationId", locationId);
                command.Parameters.AddWithValue("@statusId", statusId);
                command.Parameters.AddWithValue("@installDate", installDate);

                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
        // 3. Удаление оборудования
        public bool DeleteEquipment(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();

                string query = "DELETE FROM equipment WHERE id = @id";
                var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // 4. Поиск оборудования
        public DataTable SearchEquipment(string searchText)
        {
            var table = new DataTable();

            using (var connection = new MySqlConnection(_connectionString))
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

                var adapter = new MySqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@search", $"%{searchText}%");
                adapter.Fill(table);
            }

            return table;
        }

        // 5. Загрузка справочников (для ComboBox)
        public DataTable GetReferenceTable(string tableName)
        {
            var table = new DataTable();

            using (var connection = new MySqlConnection(_connectionString))
            {
                string query = $"SELECT id, name FROM {tableName} ORDER BY name";
                var adapter = new MySqlDataAdapter(query, connection);
                adapter.Fill(table);
            }
            return table;
        }

        // --- Вспомогательный метод ---
        private int GetIdByName(string tableName, string name, MySqlConnection connection)
        {
            string query = $"SELECT id FROM {tableName} WHERE name = @name";
            var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);

            var result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}