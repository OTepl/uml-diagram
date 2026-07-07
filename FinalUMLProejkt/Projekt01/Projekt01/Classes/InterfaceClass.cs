using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Projekt01.Classes
{
    public class InterfaceClass : ClassObject
    {
        public override List<string> GetHeaderLines()
        {
            return new List<string> { "«interface»", "class" };
        }

        public override Font GetHeaderFont() => new Font("Arial", 10, FontStyle.Italic);
    }
}
