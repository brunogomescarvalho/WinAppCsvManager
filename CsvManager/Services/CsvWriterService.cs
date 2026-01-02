using CsvManager.Models;
using CsvManager.Models.Csv;
using System;
using System.Collections.Generic;
using System.Text;

namespace CsvManager.Services
{
    public class CsvWriterService
    {
        public void Write(string filePath, List<ClientCsvModel> clients)
        {
            var lines = new List<string>
        {
            "Name;Email;Age"
        };

            lines.AddRange(
                clients.Select(c =>
                    $"{c.Name};{c.Email};{c.Age}")
            );

            File.WriteAllLines(filePath, lines);
        }
    }
}
