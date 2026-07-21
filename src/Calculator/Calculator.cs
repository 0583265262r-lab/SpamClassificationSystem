using System;
namespace SpamClassificationSystem.src.CalculatorClass
{
    class Calculator
    {
        private string[] _allData;

        public Calculator(string[] allData) 
        {
            _allData = allData;
        }
        public string excute()
        {
            List<Dictionary<TKey, TValue>> newData = Data();
        }
        private List<Dictionary> Data()
        {
            string[] Header = _allData[0].Split(',');
            foreach (string data in _allData.Skip(1))
            {

            }
        }
        private string Result()
        {

        }
        private int CalculateResulte(string order, string answer)
        {

        }
    }
}