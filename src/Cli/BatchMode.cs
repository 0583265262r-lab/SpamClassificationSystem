using SpamClassificationSystem.src.Cli;
using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Models;
using SpamClassificationSystem.src.Pipline;
using SpamClassificationSystem.src.Prediction;
using SpamClassificationSystem.src.Traning;
using System;

namespace SpamClassificationSystem.src.Cli
{
    public class BatchMode : IAppMode
    {
        private const string OutputFileName = "predictions.csv";

        private readonly IModelBuilder _modelBuilder;
        private readonly INreadable _csvReader;
        private readonly IBatchRunner _batchRunner;

        public BatchMode(IModelBuilder modelBuilder, INreadable csvReader, IBatchRunner batchRunner)
        {
            _modelBuilder = modelBuilder;
            _csvReader = csvReader;
            _batchRunner = batchRunner;
        }

        public bool CanHandle(string[] args) => args.Length == 2;

        public void Run(string[] args)
        {
            var (model, featureColumns) = _modelBuilder.Build(args[0]);
            var (inputRows, _) = CsvRowLoader.Load(_csvReader, args[1]);
            _batchRunner.Run(model, featureColumns, inputRows, OutputFileName);
        }
    }

}

///// <summary>
///// מצב 2 מהמפרט: שני ארגומנטים (נתיב קובץ אימון + נתיב קובץ קלט) ->
///// סיווג אצווה. אחריות המחלקה: לזהות שהיא רלוונטית (CanHandle),
///// לתאם בין בניית המודל (IModelBuilder), טעינת קובץ הקלט (ICsvReader),
///// והרצת הסיווג (IBatchRunner) - בלי לדעת איך אף אחת מהן עובדת בפנים.
///// </summary>
//public class BatchMode : IAppMode
//{
//    private const string OutputFileName = "predictions.csv";

//    private readonly IModelBuilder _modelBuilder;
//    private readonly INreadable _csvReader;
//    private readonly IBatchRunner _batchRunner;

//    public BatchMode(IModelBuilder modelBuilder, INreadable csvReader, IBatchRunner batchRunner)
//    {
//        _modelBuilder = modelBuilder;
//        _csvReader = csvReader;
//        _batchRunner = batchRunner;
//    }

//    public bool CanHandle(string[] args) => args.Length == 2;

//    public void Run(string[] args)
//    {
//        var (model, featureColumns) = _modelBuilder.Build(args[0]);
//        var inputData = _csvReader.LoadCsv(args[1]);
//        _batchRunner.Run(model, featureColumns, inputData, OutputFileName);
//    }
//}
