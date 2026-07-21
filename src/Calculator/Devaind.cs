using System;
namespace SpamClassificationSystem.src.Calculator
{
    class Devaind
    {
        private string[] _allData;

        public Devaind(string[] allData)
        {
            _allData = allData;
        }
        public (List<Dictionary<string , string>>, string[]) excute()
        {
            List<Dictionary<string,string>> newData = Data();
            string[] Header = _allData[0].Split(',');
            return (newData, Header);
        }
        private List<Dictionary<string, string>> Data()
        {
            List<Dictionary<string, string>> NewData = new List<Dictionary<string, string>>();
            string[] Header = _allData[0].Split(',');
            for (int indexer = 1; indexer < _allData.Length; indexer++)
            {
                NewData.Add(DictData(Header[indexer - 1], _allData[indexer])); 
            }
            return NewData;
        }
        private Dictionary<string, string> DictData(string header, string lineData)
        {
            Dictionary<string, string> data = new();

            foreach (var item in lineData.Split(","))
            {
                data[header] = item;
            }
            return data;
        }
    }
}