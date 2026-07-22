using System;
using System.Collections.Generic;
using System.Text;

namespace SpamClassificationSystem.src.Interfaces
{
    public interface INreadable
    {
        string[] LoadFile(string path);
    }
}
