using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Models;
using SpamClassificationSystem.src.Pipline;
using SpamClassificationSystem.src.Prediction;
using SpamClassificationSystem.src.Traning;
using SpamClassificationSystem.src.Cli;
using System;
namespace SpamClassificationSystem
{
    public static class Program
    {

        public static void Main(string[] args)
        {
            // הרכבת הרכיבים הקונקרטיים מול הממשקים שלהם.
            INreadable csvReader = new CsvReader();
            ICsvWriter csvWriter = new CsvWriter();
            ITrainer trainer = new NaiveBayesTrainer();
            IPredictor predictor = new NaiveBayesPredictor();
            IModelBuilder modelBuilder = new ModelBuilder(csvReader, trainer);
            IInteractiveRunner interactiveRunner = new InteractiveRunner(predictor);
            IBatchRunner batchRunner = new BatchRunner(predictor, csvWriter);

            // רשימת מצבי ההפעלה הנתמכים. הוספת מצב חדש = שורה נוספת כאן.
            var modes = new List<IAppMode>
        {
            new InteractiveMode(modelBuilder, interactiveRunner),
            new BatchMode(modelBuilder, csvReader, batchRunner),
        };

            try
            {
                var mode = modes.FirstOrDefault(m => m.CanHandle(args));
                if (mode == null)
                {
                    PrintUsage();
                    Environment.Exit(1);
                    return;
                }

                mode.Run(args);
            }
            catch (Exception ex)
            {
                // תפיסה מרכזית אחת לכל שגיאה בלתי צפויה (קובץ חסר, קובץ פגום
                // וכו') - האפליקציה לעולם לא תקרוס עם stack trace גולמי.
                Console.Error.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("שימוש:");
            Console.WriteLine("  מצב אינטראקטיבי: SpamClassificationSystem <train.csv>");
            Console.WriteLine("  מצב אצווה:       SpamClassificationSystem <train.csv> <input.csv>");
        }
    }
}