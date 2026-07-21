using SpamClassificationSystem.src.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Traning
{
    public interface ITrainer
    {
        public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows);
    }
}
