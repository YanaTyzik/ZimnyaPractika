using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EquipmentAccountingSystem
{
    public partial class Form1 : Form
    {
        private EquipmentService _equipmentService;
        private ExcelExporter _excelExporter;
        private string connectionString = "server=localhost;user=root;password=ваш_пароль;database=equipment_db;port=3306;";

        public Form1()
        {
            InitializeComponent();
            _equipmentService = new EquipmentService(connectionString);
            _excelExporter = new ExcelExporter();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEquipmentTable();
            LoadComboBoxes();
        }

        // Загрузить таблицу с оборудованием
        private void LoadEquipmentTable()
        {
            try
            {
                DataTable table = _equipmentService.GetAllEquipment();
                dataGridViewEquipment.DataSource = table;

                // Настройка заголовков
                if (table.Columns.Contains("id"))
                    dataGridViewEquipment.Columns["id"].Visible = false;

                statusLabel.Text = $"Загружено записей: {table.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Загрузить справочники в ComboBox
        private void LoadComboBoxes()
        {
            try
            {
                // Типы оборудования
                DataTable types = _equipmentService.GetReference("types");
                comboBoxType.DataSource = types;
                comboBoxType.DisplayMember = "name";
                comboBoxType.ValueMember = "id";

                // Места установки
                DataTable locations = _equipmentService.GetReference("locations");
                comboBoxLocation.DataSource = locations;
                comboBoxLocation.DisplayMember = "name";
                comboBoxLocation.ValueMember = "id";

                // Статусы
                DataTable statuses = _equipmentService.GetReference("statuses");
                comboBoxStatus.DataSource = statuses;
                comboBoxStatus.DisplayMember = "name";
                comboBoxStatus.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Кнопка "Добавить"
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string result = _equipmentService.AddEquipment(
                textBoxName.Text,
                comboBoxType.Text,
                textBoxModel.Text,
                textBoxSerial.Text,
                comboBoxLocation.Text,
                comboBoxStatus.Text,
                dateTimePickerInstall.Value
            );

            MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                result.Contains("Ошибка") ? MessageBoxIcon.Error : MessageBoxIcon.Information);

            if (!result.Contains("Ошибка"))
            {
                // Очистить поля и обновить таблицу
                ClearForm();
                LoadEquipmentTable();
            }
        }
        // Кнопка "Удалить"
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите оборудование для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridViewEquipment.SelectedRows[0].Cells["id"].Value);

            DialogResult confirm = MessageBox.Show("Удалить выбранное оборудование?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string result = _equipmentService.DeleteEquipment(id);
                MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                    result.Contains("Ошибка") ? MessageBoxIcon.Error : MessageBoxIcon.Information);

                LoadEquipmentTable();
            }
        }
        // Кнопка "Обновить"
        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadEquipmentTable();
            textBoxSearch.Clear();
        }

        // Кнопка "Экспорт в Excel"
        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (dataGridViewEquipment.DataSource is DataTable table)
            {
                string result = _excelExporter.ExportToExcel(table);
                MessageBox.Show(result, "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Поиск при вводе текста
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable table = _equipmentService.SearchEquipment(textBoxSearch.Text);
                dataGridViewEquipment.DataSource = table;
                statusLabel.Text = $"Найдено записей: {table.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка поиска", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Очистка формы
        private void ClearForm()
        {
            textBoxName.Clear();
            textBoxModel.Clear();
            textBoxSerial.Clear();
            dateTimePickerInstall.Value = DateTime.Now;
        }
    }
}
