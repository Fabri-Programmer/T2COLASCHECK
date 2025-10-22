using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2COLAS
{
    internal class Nodo
    {

        private double num;
        private Nodo sgt;

        public double Num { get => num; set => num = value; }
        internal Nodo Sgt { get => sgt; set => sgt = value; }
    }
}
