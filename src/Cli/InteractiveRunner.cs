using System;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Models;

namespace SpamClassificationSystem.src.Cli
{
    public class InteractiveRunner : IInteractiveRunner
    {
        private readonly IPredictor _predictor;

        public InteractiveRunner(IPredictor predictor)
        {
            _predictor = predictor;
        }

        public void Run(NaiveBayesModel model, List<string> featureColumns)
        {
            while (true)
            {
                var sample = ReadSampleFromUser(featureColumns);
                if (sample == null)
                {
                    break;
                }

                var prediction = _predictor.Predict(model, sample);
                Console.WriteLine($"Prediction: {prediction}");
                Console.WriteLine();
            }
        }

        private static Dictionary<string, string>? ReadSampleFromUser(List<string> featureColumns)
        {
            var sample = new Dictionary<string, string>();

            for (int i = 0; i < featureColumns.Count; i++)
            {
                var feature = featureColumns[i];
                Console.Write($"{feature}: ");
                var input = Console.ReadLine();
                
               
                //bool isFirstFeature = i == 0;
                if ( string.IsNullOrWhiteSpace(input))
                {
                    return null;
                }
                input = char.ToUpper(input[0]) + input[1..];
                sample[feature] = input?.Trim() ?? string.Empty;
            }

            return sample;
        }
    }

}

