using CsvManager.Models;
using CsvManager.Models.Csv;
using CsvManager.Models.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CsvManager.Views.CsvGrid
{
    public partial class UserControlClientCsv : UserControl
    {

        public Action<GridValidationError?>? ValidationChanged;
        public UserControlClientCsv()
        {
            InitializeComponent();
            ConfigureGrid();
            CreateColumns();
            ConfigureRowStyles();
        }
        public void UpdateTable(List<ClientCsvModel> clients)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = new BindingList<ClientCsvModel>(clients);
        }

        public List<ClientCsvModel> GetTableItems()
        {
            if (dataGridView1.DataSource is not BindingList<ClientCsvModel> source)
                return [];

            return [.. source
                .Where(c =>
                    !string.IsNullOrWhiteSpace(c.Name) &&
                    !string.IsNullOrWhiteSpace(c.Email) &&
                    c.Age > 0)];
        }

        public bool HasValidationErrors()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (!IsRowValid(row))
                    return true;
            }

            return false;
        }

        public void ClearSelection()
        {
            dataGridView1.ClearSelection();
        }


        private void ConfigureGrid()
        {
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = true;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.CellLeave += ValidateCell;

            dataGridView1.CurrentCellDirtyStateChanged += (_, _) =>
            {
                if (dataGridView1.IsCurrentCellDirty)
                    dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ClientCsvModel.Name),
                HeaderText = "Nome"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ClientCsvModel.Email),
                HeaderText = "Email"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ClientCsvModel.Age),
                HeaderText = "Idade"             
            });
        }

        private void ConfigureRowStyles()
        {
            dataGridView1.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                SelectionBackColor = Color.LightYellow,
                SelectionForeColor = Color.Black
            };

            dataGridView1.RowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                SelectionBackColor = Color.LightYellow,
                SelectionForeColor = Color.Black
            };
        }


        private void ValidateCell(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
         
            var row = dataGridView1.Rows[e.RowIndex];
            var cell = row.Cells[e.ColumnIndex];

            bool isValid = IsCellValid(cell);

            if (!isValid)
            {
                ValidationChanged?.Invoke(
                    new GridValidationError(
                        cell.OwningColumn.HeaderText,
                        row.Index,
                        $"inválido"
                    )
                );
            }
            else
            {
                ValidationChanged?.Invoke(null);
            }
        }


        private static bool IsRowValid(DataGridViewRow row)
        {
            if (row.IsNewRow)
                return true;

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (!IsCellValid(cell))
                    return false;
            }

            return true;
        }

        private static bool IsCellValid(DataGridViewCell cell)
        {
            var value = cell.Value?.ToString();

            return cell.ColumnIndex switch
            {
                0 => !string.IsNullOrWhiteSpace(value),
                1 => !string.IsNullOrWhiteSpace(value) && value.Contains('@'),
                2 => !string.IsNullOrWhiteSpace(value)
                     && int.TryParse(value, out var age)
                     && age > 0,
                _ => true
            };
        }
    }
}
