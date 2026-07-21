using System;
using System.Collections.Generic;

namespace SpamClassificationSystem.src.Calculator
{
    class Devaind
    {
        private string[] _allData;

        public Devaind(string[] allData)
        {
            _allData = allData;
        }

        public (List<Dictionary<string, string>> Rows, string[] Headers) excute()
        {
            string[] headers = _allData[0].Split(',');
            List<Dictionary<string, string>> newData = Data(headers);
            return (newData, headers);
        }

        private List<Dictionary<string, string>> Data(string[] headers)
        {
            List<Dictionary<string, string>> newData = new List<Dictionary<string, string>>();

            for (int indexer = 1; indexer < _allData.Length; indexer++)
            {
                newData.Add(DictData(headers, _allData[indexer]));
            }

            return newData;
        }

        private Dictionary<string, string> DictData(string[] headers, string lineData)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();
            string[] values = lineData.Split(',');

            if (values.Length != headers.Length)
            {
                throw new FormatException(
                    $"Row has {values.Length} value(s) but {headers.Length} were expected: '{lineData}'");
            }

            for (int i = 0; i < headers.Length; i++)
            {
                row[headers[i].Trim()] = values[i].Trim();
            }

            return row;
        }
    }
}