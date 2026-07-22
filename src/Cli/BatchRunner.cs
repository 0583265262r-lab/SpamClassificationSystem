using System;
using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Models;
using SpamClassificationSystem.src.Pipline;
using SpamClassificationSystem.src.Prediction;
using SpamClassificationSystem.src.Traning;
using SpamClassificationSystem.src.Cli;

namespace SpamClassificationSystem.src.Cli
{
    public class BatchRunner : IBatchRunner
    {
        private readonly IPredictor _predictor;
        private readonly ICsvWriter _csvWriter;

        public BatchRunner(IPredictor predictor, ICsvWriter csvWriter)
        {
            _predictor = predictor;
            _csvWriter = csvWriter;
        }

        public void Run(
            NaiveBayesModel model,
            List<string> featureColumns,
            List<Dictionary<string, string>> inputRows,
            string outputPath)
        {
            var predictions = new List<string>(inputRows.Count);

            for (int i = 0; i < inputRows.Count; i++)
            {
                var row = inputRows[i];

                var sample = featureColumns
                    .Where(row.ContainsKey)
                    .ToDictionary(fc => fc, fc => row[fc]);

                var prediction = _predictor.Predict(model, sample);
                predictions.Add(prediction);

                var values = string.Join(",", featureColumns.Select(fc => row.TryGetValue(fc, out var v) ? v : string.Empty));
                Console.WriteLine($"Row {i + 1}: {values} -> {prediction}");
            }

            _csvWriter.WritePredictions(outputPath, featureColumns, inputRows, predictions, "Prediction");
        }
    }
}


///// <summary>
///// מימוש קונקרטי של IBatchRunner: מסווג כל שורה בקובץ הקלט שכבר נטען,
///// מדפיס אותה למסך בפורמט "Row N: v1,v2,... -> Prediction", ולבסוף כותב
///// את כל התוצאות לקובץ predictions.csv. תלוי רק בממשקים (IPredictor,
///// ICsvWriter) - לא במימושים קונקרטיים (DIP).
///// </summary>
//public class BatchRunner : IBatchRunner
//{
//    private readonly IPredictor _predictor;
//    private readonly ICsvWriter _csvWriter;

//    public BatchRunner(IPredictor predictor, ICsvWriter csvWriter)
//    {
//        _predictor = predictor;
//        _csvWriter = csvWriter;
//    }

//    public void Run(
//        NaiveBayesModel model,
//        List<string> featureColumns,
//        CsvData inputData,
//        string outputPath)
//    {
//        var predictions = new List<string>(inputData.Rows.Count);

//        for (int i = 0; i < inputData.Rows.Count; i++)
//        {
//            var row = inputData.Rows[i];

//            var sample = featureColumns
//                .Where(row.ContainsKey)
//                .ToDictionary(fc => fc, fc => row[fc]);

//            var prediction = _predictor.Predict(model, sample);
//            predictions.Add(prediction);

//            var values = string.Join(",", featureColumns.Select(fc => row.TryGetValue(fc, out var v) ? v : string.Empty));
//            Console.WriteLine($"Row {i + 1}: {values} -> {prediction}");
//        }

//        _csvWriter.WritePredictions(outputPath, featureColumns, inputData.Rows, predictions, "Prediction");
//    }
//}
