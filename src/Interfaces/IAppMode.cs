using System;
namespace SpamClassificationSystem.src.Cli
{
    public interface IAppMode
    {
        bool CanHandle(string[] args);

        void Run(string[] args);
    }

}
