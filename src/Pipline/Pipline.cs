using SpamClassificationSystem.src.data;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Validator;
using SpamClassificationSystem.src.Calculator;
using SpamClassificationSystem.src.Traning;
using System;
using System.Data;
namespace SpamClassificationSystem.src.Pipline
{
    class Pipline
    {
        private string _path;
        INreadable rf = new CsvReader();
        public Pipline(string path)
        {
            _path = path;
        }
        public void excute()
        {

            Devaind cal = new Devaind(ReadFile(_path));
            var (list, arry) = cal.excute();
            NaiveBayesTrainer trainer = new NaiveBayesTrainer();
            trainer.Train(arry, list);
        }
        private string[] ReadFile(string filename)
        {
            string[] allData = rf.LoadFile(filename);


            CsvValidator cv = new CsvValidator(allData);
            string[] ValidData = cv.CleanRows();
            //Console.WriteLine(ValidData[0]);

            return ValidData;
        }
    }
}