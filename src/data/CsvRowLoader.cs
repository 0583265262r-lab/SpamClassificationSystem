using SpamClassificationSystem.src.Calculator;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Validator;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.data
{
    public static class CsvRowLoader
    {
        public static (List<Dictionary<string, string>> Rows, string[] Headers) Load(INreadable reader, string path)
        {
            string[] rawLines = reader.LoadFile(path);

            var validator = new CsvValidator(rawLines);
            string[] cleanDataRows = validator.CleanRows();

    
            string headerLine = rawLines[0];
            string[] fullClean = new[] { headerLine }.Concat(cleanDataRows).ToArray();

            var parser = new Devaind(fullClean);
            return parser.excute();
        }
    }
}
