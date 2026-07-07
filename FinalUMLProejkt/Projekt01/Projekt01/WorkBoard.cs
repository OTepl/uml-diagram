using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Projekt01.Classes;

namespace Projekt01
{
    public class WorkBoard
    {

        private List<ClassObject> classO = new List<ClassObject>();
        public int Width { get; set; }

        public int Height { get; set; }

        public WorkBoard(int width, int height)
        {
            this.Width = width;
            this.Height = height;
        }

        public void Draw(Graphics g)
        {
            foreach (ClassObject b in classO)
            {
                b.Draw(g);
            }
        }

      
    }
}
