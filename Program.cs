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
<<<<<<< HEAD
            
=======

>>>>>>> f25d59fab9a9ec6ecbc043e278aa6f8d9720c4a6
            INreadable csvReader = new CsvReader();
            ICsvWriter csvWriter = new CsvWriter();
            ITrainer trainer = new NaiveBayesTrainer();
            IPredictor predictor = new NaiveBayesPredictor();
            IModelBuilder modelBuilder = new ModelBuilder(csvReader, trainer);
            IInteractiveRunner interactiveRunner = new InteractiveRunner(predictor);
            IBatchRunner batchRunner = new BatchRunner(predictor, csvWriter);

<<<<<<< HEAD
            
=======
>>>>>>> f25d59fab9a9ec6ecbc043e278aa6f8d9720c4a6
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
<<<<<<< HEAD
                
=======
>>>>>>> f25d59fab9a9ec6ecbc043e278aa6f8d9720c4a6
                Console.Error.WriteLine($"Error: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private static void PrintUsage()
        {
<<<<<<< HEAD
            Console.WriteLine("Use:");
            Console.WriteLine("Interactive mode: SpamClassificationSystem <train.csv>");
            Console.WriteLine("Batch mode: SpamClassificationSystem <train.csv> <input.csv>");
=======
            //Console.WriteLine("Usage:");
            //Console.WriteLine("Interactive mode: SpamClassificationSystem <train.csv>");
            //Console.WriteLine("Batch mode: SpamClassificationSystem <train.csv> <input.csv>");
>>>>>>> f25d59fab9a9ec6ecbc043e278aa6f8d9720c4a6
        }
    }
}