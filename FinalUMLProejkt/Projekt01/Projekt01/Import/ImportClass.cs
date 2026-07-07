using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace Projekt01.Import
{
    public class ImportClass
    {
        public string Name { get; set; } = "";
        public string ClassType { get; set; } = "class";
        public bool IsAbstract { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public List<Attributes> Attributes { get; set; } = new List<Attributes>();
        public List<Operations> Operations { get; set; } = new List<Operations>();
    }
}
