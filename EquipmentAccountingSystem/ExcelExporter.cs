using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EquipmentAccountingSystem
{
    public class ExcelExporter
    {
        // экспорт в CSV
        public string ExportToCsv(DataTable dataTable)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"Оборудование_{DateTime.Now:ddMMyyyy}.csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                    {
                        for (int i = 0; i < dataTable.Columns.Count; i++)
                        {
                            writer.Write(dataTable.Columns[i].ColumnName);
                            if (i < dataTable.Columns.Count - 1) writer.Write(";");
                        }
                        writer.WriteLine();
                        foreach (DataRow row in dataTable.Rows)
                        {
                            for (int i = 0; i < dataTable.Columns.Count; i++)
                            {
                                string value = row[i].ToString();
                                writer.Write(value);
                                if (i < dataTable.Columns.Count - 1) writer.Write(";");
                            }
                            writer.WriteLine();
                        }
                    }
                    return $"Файл сохранен: {saveDialog.FileName}";
                }
                return "Экспорт отменен";
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
    }
}
