using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;
using SpamClassificationSystem.src.Models;

namespace SpamClassificationSystem.src.Traning
{
    public class Traning : ITrainer
    {
        public NaiveBayesModel Train(string[] headers, List<Dictionary<string, string>> rows)
        {
            int numbersOfRows = rows.Count;
            var targetColumn = rows[0].Keys.Last();
            List<string> featureColumns = new List<string>();
            foreach (string feature in headers)
                { featureColumns.Add(feature);}
            var labels = rows.Select(r => r[targetColumn]).Distinct().ToList();
            var priors = CalculatePriors(rows, targetColumn, labels);
            var conditional = CalculateConditional(rows, targetColumn, featureColumns, labels);
            var unseen = CalculateUnseen(rows, targetColumn, featureColumns, labels);

            return new NaiveBayesModel(labels, priors, conditional, unseen);
        }
        private static Dictionary<string, double> CalculatePriors(
                List<Dictionary<string, string>> rows,
                string targetColumn,
                List<string> labels)
        {
                int n = rows.Count;
                var priors = new Dictionary<string, double>();

                foreach (var label in labels)
                {
                    int count = rows.Count(r => r[targetColumn] == label);
                    priors[label] = (double)count / n;
                }

                return priors;
        }
        private static Dictionary<(string, string, string), double> CalculateConditional(
        List<Dictionary<string, string>> rows,
        string targetColumn,
        List<string> featureColumns,
        List<string> labels)
        {
            var conditional = new Dictionary<(string, string, string), double>();

            foreach (var label in labels)
            {
                var labelRows = rows.Where(r => r[targetColumn] == label).ToList();

                foreach (var feature in featureColumns)
                {
                    var distinctValues = rows.Select(r => r[feature]).Distinct().ToList();
                    int distinctCount = distinctValues.Count;

                    foreach (var value in distinctValues)
                    {
                        int match = labelRows.Count(r => r[feature] == value);
                        conditional[(label, feature, value)] =
                            (match + 1.0) / (labelRows.Count + distinctCount);
                    }
                }
            }

            return conditional;
        }
        private static Dictionary<(string, string), double> CalculateUnseen(
        List<Dictionary<string, string>> rows,
        string targetColumn,
        List<string> featureColumns,
        List<string> labels)
        {
            var unseen = new Dictionary<(string, string), double>();

            foreach (var label in labels)
            {
                var labelRows = rows.Where(r => r[targetColumn] == label).ToList();

                foreach (var feature in featureColumns)
                {
                    int distinctCount = rows.Select(r => r[feature]).Distinct().Count();
                    unseen[(label, feature)] = 1.0 / (labelRows.Count + distinctCount);
                }
            }

            return unseen;
        }



    }
}
