using System;
using SpamClassificationSystem.src.Models;

namespace SpamClassificationSystem.src.Cli
{
    public interface IInteractiveRunner
    {
        void Run(NaiveBayesModel model, List<string> featureColumns);
    }
}

