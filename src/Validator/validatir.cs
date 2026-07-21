using System;
namespace SpamClassificationSystem.src.Validator
{
    class CsvValidator
    {
        private string[] _allData;

        public CsvValidator(string[] allData) 
        {
            _allData = allData;
        }
        public string[] CleanRows()
        {
            List<string> ValidRow = new List<string>();
            int DataLength = _allData[0].Length;

            foreach (string row in _allData.Skip(1))
            {
                bool hasEmpty = row.Any(x => string.IsNullOrWhiteSpace(x));

                if (row.Length != DataLength && !hasEmpty)
                    ValidRow.Add(row);  
                
            }
            string[] ValidData = ValidRow.ToArray();
            return ValidData;
        }
    }
}