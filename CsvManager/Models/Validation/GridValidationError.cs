using System;
using System.Collections.Generic;
using System.Text;

namespace CsvManager.Models.Validation
{
    public sealed class GridValidationError
    {
        public string Column { get; }
        public int RowIndex { get; }
        public string Message { get; }

        public GridValidationError(string column, int rowIndex, string message)
        {
            Column = column;
            RowIndex = rowIndex;
            Message = message;
        }
    }

}
