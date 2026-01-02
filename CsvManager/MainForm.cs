using CsvManager.Models;
using CsvManager.Models.Validation;
using CsvManager.Services;
using System;
using System.Windows.Forms;

namespace CsvManager
{
    public partial class MainForm : Form
    {
        private readonly CsvController _csvController;
        private CsvScreenState _currentState = CsvScreenState.Empty;

        public MainForm()
        {
            InitializeComponent();

            _csvController = new CsvController(
                new CsvReaderService(),
                new CsvWriterService()
            );

            SetScreenState(CsvScreenState.Empty);

            _csvController.ValidationChanged += OnValidationChanged;

        }

        private void ImportCsvMenuItem_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                Title = "Import CSV File"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            var csvView = _csvController.LoadCsv(dialog.FileName);

            ShowGrid(csvView);

            SetScreenState(
                CsvScreenState.ViewingExisting,
                $"Exibindo arquivo: {dialog.FileName}"
            );
        }

        private void NewCsvMenuItem_Click(object sender, EventArgs e)
        {
            var csvView = _csvController.NewCsv();

            ShowGrid(csvView);

            SetScreenState(CsvScreenState.CreatingNew);
        }

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            if (!_csvController.Save())
            {
                MessageBox.Show(
                    "Existem erros ou o arquivo ainda não foi definido.",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Arquivo salvo com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnSaveNew_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = "csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            if (!_csvController.SaveAs(dialog.FileName))
            {
                MessageBox.Show(
                    "Existem linhas inválidas.",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            SetScreenState(
                CsvScreenState.ViewingExisting,
                $"Arquivo salvo como: {dialog.FileName}"
            );

            MessageBox.Show(
                "Arquivo salvo com sucesso!",
                "Sucesso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void SetScreenState(CsvScreenState state, string? footerText = null)
        {
            _currentState = state;

            btnSaveChanges.Visible = state == CsvScreenState.ViewingExisting;
            btnSaveNew.Visible = state == CsvScreenState.CreatingNew;

            btnSaveChanges.Enabled = btnSaveChanges.Visible;
            btnSaveNew.Enabled = btnSaveNew.Visible;

            txtFooter.Text = state switch
            {
                CsvScreenState.Empty => "Nenhum arquivo carregado",
                CsvScreenState.CreatingNew => "Criando novo CSV",
                CsvScreenState.ViewingExisting => footerText ?? string.Empty,
                _ => string.Empty
            };
        }

        private void ShowGrid(UserControl csvView)
        {
            csvView.Dock = DockStyle.Fill;

            panel.Controls.Clear();
            panel.Controls.Add(csvView);
        }

        private void OnValidationChanged(GridValidationError? error)
        {
            if (error == null)
            {
                return;
            }

            txtFooter.Text =
                $"Linha {error.RowIndex + 1}, campo '{error.Column}': {error.Message}";
        }
    }

    public enum CsvScreenState
    {
        Empty,
        ViewingExisting,
        CreatingNew
    }
}
