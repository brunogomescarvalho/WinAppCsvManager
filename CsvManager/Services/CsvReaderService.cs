using CsvManager.Models;
using CsvManager.Models.Csv;
using System;
using System.Collections.Generic;
using System.Text;

namespace CsvManager.Services
{
    public class CsvReaderService
    {
        public List<ClientCsvModel> Read(string filePath)
        {
            var lines = File.ReadAllLines(filePath);

            return lines
                .Skip(1)
                .Select(line =>
                {
                    var data = line.Split(';');

                    return new ClientCsvModel
                    {
                        Name = data[0],
                        Email = data[1],
                        Age = int.Parse(data[2])
                    };
                })
                .ToList();
        }
    }

}
