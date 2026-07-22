using SpamClassificationSystem.src.Calculator;
using SpamClassificationSystem.src.Interfaces;
using SpamClassificationSystem.src.Validator;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.data
{
    /// <summary>
    /// שכבת עזר משותפת: קוראת קובץ CSV גולמי (path -> string[]),
    /// מנקה שורות פגומות (CsvValidator), ומפרקת אותן לרשימת מילונים +
    /// מערך כותרות (Devaind). ModelBuilder (נתוני אימון) ו-BatchMode
    /// (נתוני קלט לחיזוי) שניהם משתמשים בזה, כדי שצינור העיבוד
    /// "קרא -> נקה -> פרק" יתקיים במקום אחד בלבד ולא ישוכפל.
    /// </summary>
    public static class CsvRowLoader
    {
        public static (List<Dictionary<string, string>> Rows, string[] Headers) Load(INreadable reader, string path)
        {
            string[] rawLines = reader.LoadFile(path);

            var validator = new CsvValidator(rawLines);
            string[] cleanDataRows = validator.CleanRows();

            // CleanRows() מדלגת פנימית על שורת הכותרת ומחזירה רק שורות
            // נתונים תקינות (בלי הכותרת) - לכן מדביקים אותה בחזרה לפני
            // שמעבירים ל-Devaind, שמצפה ששורה 0 תהיה הכותרת.
            string headerLine = rawLines[0];
            string[] fullClean = new[] { headerLine }.Concat(cleanDataRows).ToArray();

            var parser = new Devaind(fullClean);
            return parser.excute();
        }
    }
}
