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
        // Экспорт DataTable в Excel
        public string ExportToExcel(DataTable dataTable, string fileName = "Оборудование.xlsx")
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx|Все файлы (*.*)|*.*";
                saveDialog.FileName = fileName;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(dataTable, saveDialog.FileName.Replace(".xlsx", ".csv"));
                    return $"Файл сохранен: {saveDialog.FileName}";
                }

                return "Экспорт отменен";
            }
            catch (Exception ex)
            {
                return $"Ошибка экспорта: {ex.Message}";
            }
        }
        // экспорт в CSV
        private void ExportToCsv(DataTable dataTable, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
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
                        writer.Write(row[i].ToString());
                        if (i < dataTable.Columns.Count - 1) writer.Write(";");
                    }
                    writer.WriteLine();
                }
            }
        }
    }
 }
