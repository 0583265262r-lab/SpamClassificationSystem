using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Models
{
    public class NaiveBayesModel
    {
        public List<string> Labels { get; }
        public Dictionary<string, double> Priors { get; }
        public Dictionary<(string Label, string Feature, string Value), double> Conditional { get; }
        public Dictionary<(string Label, string Feature), double> Unseen { get; }

        public NaiveBayesModel(
            List<string> labels,
            Dictionary<string, double> priors,
            Dictionary<(string, string, string), double> conditional,
            Dictionary<(string, string), double> unseen)
        {
            Labels = labels;
            Priors = priors;
            Conditional = conditional;
            Unseen = unseen;
        }
    }
}
