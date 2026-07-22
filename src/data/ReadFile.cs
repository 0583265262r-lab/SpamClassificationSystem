using SpamClassificationSystem.src.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.data
{
    public class CsvReader: INreadable
    {
        public string[] LoadFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"CSV file not found:{path}");
            }
            string[] lines;
            try
            {
               lines = File.ReadAllLines(path);
                //Console.WriteLine(lines[0]);
            }
            catch (Exception ex)
            {
                throw new IOException($"The file cannot be read '{path}': {ex.Message}");
            }
            if (lines.Length== 0)
            {
                throw new ArgumentException("");
            }
            //Console.WriteLine(lines[0]);
            return lines;
        }
        

    }
}
