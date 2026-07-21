using System;
using SpamClassificationSystem.src.Pipline;
namespace SpamClassificationSystem
{
    class Program
    {
        static void Main()
        {
            Pipline pipline = new Pipline("C:\\Users\\user1\\OneDrive\\שולחן העבודה\\week_projects\\SpamClassificationSystem\\src\\SampleData\\train.csv");
            pipline.excute();
        }
    }
}