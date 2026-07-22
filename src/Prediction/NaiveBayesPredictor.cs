using SpamClassificationSystem.src.Models;
using System;
using System.Collections.Generic;
using System.Text;
using SpamClassificationSystem.src.Interfaces;

namespace SpamClassificationSystem.src.Prediction
{
    public class NaiveBayesPredictor : IPredictor
    {
        public string Predict(NaiveBayesModel model, Dictionary<string, string> sample)
        {
            string? bestLabel = null;
            double bestScore = double.NegativeInfinity;

            foreach (var label in model.Labels)
            {
                double score = model.Priors[label];

                foreach (var (feature, value) in sample)
                {
                    if (model.Conditional.TryGetValue((label, feature, value), out var p))
                    {
                        score *= p;
                    }
                    else if (model.Unseen.TryGetValue((label, feature), out var pUnseen))
                    {
                        score *= pUnseen;
                    }
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestLabel = label;
                }
            }

            return bestLabel ?? string.Empty;
        }
    }

}
