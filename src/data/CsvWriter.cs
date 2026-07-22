using SpamClassificationSystem.src.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.data
{
    public class CsvWriter : ICsvWriter
    {
        public void WritePredictions(
            string path,
            List<string> featureColumns,
            List<Dictionary<string, string>> rows,
            List<string> predictions,
            string predictionColumnName)
        {
            if (rows.Count != predictions.Count)
            {
                throw new ArgumentException("The number of rows and the number of predictions do not match.");
            }

            var lines = new List<string> { string.Join(",", featureColumns) + "," + predictionColumnName };

            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var values = featureColumns.Select(fc => row.TryGetValue(fc, out var v) ? v : string.Empty);
                lines.Add(string.Join(",", values) + "," + predictions[i]);
            }

            File.WriteAllLines(path, lines);
        }
    }
}
