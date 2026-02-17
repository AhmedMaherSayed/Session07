using System;
using System.Collections.Generic;
using System.Text;

namespace Session07
{
    internal class TypeA
    {
        // fileds (Attributes)
        private int _x;

        public int Y { get; set; }
        // Properties
        public int X
        {
            get { return _x; }
            set { _x = value <= 7000 ? 7000 : value; }
        }

        // Constructors


        // Methods (Behaviors)

    }
}
