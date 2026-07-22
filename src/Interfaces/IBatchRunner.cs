using System;
using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Models;
using SpamClassificationSystem.src.Pipline;
using SpamClassificationSystem.src.Prediction;
using SpamClassificationSystem.src.Traning;

namespace SpamClassificationSystem.src.Cli
{
    public interface IBatchRunner
    {
        void Run(NaiveBayesModel model, List<string> featureColumns, List<Dictionary<string, string>> inputRows, string outputPath);
    }
}

