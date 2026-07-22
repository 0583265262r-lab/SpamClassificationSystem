using SpamClassificationSystem.src.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Interfaces
{
    public interface IModelBuilder
    {
        (NaiveBayesModel Model, List<string> FeatureColumns) Build(string trainPath);
    }
}
