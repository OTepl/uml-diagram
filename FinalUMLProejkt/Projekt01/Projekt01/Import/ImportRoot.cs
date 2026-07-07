using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt01.Import
{
    public class ImportRoot
    {
        public List<ImportClass> Classes { get; set; } = new List<ImportClass>();
        public List<ImportConnection> Connections { get; set; } = new List<ImportConnection>();
    }
}
