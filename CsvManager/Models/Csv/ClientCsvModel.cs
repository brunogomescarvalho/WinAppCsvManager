using System;
using System.Collections.Generic;
using System.Text;

namespace CsvManager.Models.Csv
{
    public class ClientCsvModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? Age { get; set; }
    }
}
