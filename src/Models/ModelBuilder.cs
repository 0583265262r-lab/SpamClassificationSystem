using SpamClassificationSystem.src.Calculator;
using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Traning;
using SpamClassificationSystem.src.Validator;
using SpamClassificationSystem.src.Cli;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Models
{
    public class ModelBuilder : IModelBuilder
    {
        private readonly INreadable _csvReader;
        private readonly ITrainer _trainer;

        public ModelBuilder(INreadable csvReader, ITrainer trainer)
        {
            _csvReader = csvReader;
            _trainer = trainer;
        }

        public (NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath)
        {
            // 1-3. קריאה + ניקוי + פירוק - הכל מרוכז ב-CsvRowLoader המשותף
            var (rows, headers) = CsvRowLoader.Load(_csvReader, trainPath);

            // 4. העמודה האחרונה היא התווית (spam/ham), כל השאר הן פיצ'רים
            string targetColumn = headers.Last();
            List<string> featureColumns = headers.Where(h => h != targetColumn).ToList();

            // 5. אימון המודל על השורות המפורקות
            var model = _trainer.Train(headers, rows);

            Console.WriteLine($"Model trained on {rows.Count} rows.");

            return (model, featureColumns);
        }
    }
}
