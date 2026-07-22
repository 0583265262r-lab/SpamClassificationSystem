using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Interfaces
{
    public interface ICsvWriter
    {
        void WritePredictions(
            string path,
            List<string> featureColumns,
            List<Dictionary<string, string>> rows,
            List<string> predictions,
            string predictionColumnName);
    }
}
