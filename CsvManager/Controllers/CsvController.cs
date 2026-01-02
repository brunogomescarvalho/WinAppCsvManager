using CsvManager.Models;
using CsvManager.Models.Validation;
using CsvManager.Services;
using CsvManager.Views.CsvGrid;

internal class CsvController
{
    private readonly CsvReaderService _csvReader;
    private readonly CsvWriterService _csvWriter;

    private UserControlClientCsv? _csvGridView;
    private string? _currentFilePath;

    public event Action<GridValidationError?>? ValidationChanged;

    public CsvController(
        CsvReaderService csvReader,
        CsvWriterService csvWriter)
    {
        _csvReader = csvReader;
        _csvWriter = csvWriter;
    }

    public bool HasFile => !string.IsNullOrWhiteSpace(_currentFilePath);

    public UserControl LoadCsv(string filePath)
    {
        _currentFilePath = filePath;

        var clients = _csvReader.Read(filePath);

        if (_csvGridView == null)
        {
            _csvGridView = new UserControlClientCsv();
            HookGridEvents();
        }
        _csvGridView.UpdateTable(clients);

        return _csvGridView;
    }

    public UserControl NewCsv()
    {
        _currentFilePath = null;

        if (_csvGridView == null)
        {
            _csvGridView = new UserControlClientCsv();
            HookGridEvents();
        }

        _csvGridView.UpdateTable([]);

        return _csvGridView;
    }

    public bool Save()
    {
        if (_csvGridView is null)
            return false;

        if (_csvGridView.HasValidationErrors())
            return false;

        if (!HasFile)
            return false;

        var clients = _csvGridView.GetTableItems();
        _csvWriter.Write(_currentFilePath!, clients);

        _csvGridView.ClearSelection();

        return true;
    }

    public bool SaveAs(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return false;

        _currentFilePath = filePath;
        return Save();
    }

    private void HookGridEvents()
    {
        _csvGridView!.ValidationChanged += error =>
            ValidationChanged?.Invoke(error);
    }
}
