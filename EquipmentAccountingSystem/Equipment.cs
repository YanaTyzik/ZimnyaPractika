using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccountingSystem
{
    public class Equipment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public DateTime InstallationDate { get; set; }

        // Конструктор по умолчанию
        public Equipment()
        {
            InstallationDate = DateTime.Now; // По умолчанию сегодняшняя дата
        }

        // Конструктор с параметрами для удобства
        public Equipment(string name, string type, string model, string serial,
                        string location, string status, DateTime installDate)
        {
            Name = name;
            Type = type;
            Model = model;
            SerialNumber = serial;
            Location = location;
            Status = status;
            InstallationDate = installDate;
        }
    }
}
