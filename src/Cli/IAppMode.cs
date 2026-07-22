using System;
namespace SpamClassificationSystem.src.Cli
{
    public interface IAppMode
    {
        /// <summary>בודק אם מצב זה יודע לטפל בארגומנטים הנתונים (למשל, לפי כמות הארגומנטים).</summary>
        bool CanHandle(string[] args);

        /// <summary>מריץ את מצב ההפעלה. ייקרא רק אם CanHandle(args) החזירה true.</summary>
        void Run(string[] args);
    }

}
