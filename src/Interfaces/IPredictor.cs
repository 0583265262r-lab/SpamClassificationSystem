using SpamClassificationSystem.src.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Interfaces
{
    public interface IPredictor
    {
        string Predict(NaiveBayesModel model, Dictionary<string, string> sample);
    }
}
