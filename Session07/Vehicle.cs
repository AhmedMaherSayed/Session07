using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session07
{
    internal class Vehicle : IMoveable, IFlyable
    {

       public virtual void MoveForward()
        {
            Console.WriteLine("Moving Forward on Ground");
        }
       
        public virtual void MoveBackward()
        {
            Console.WriteLine("Moving Backward on Ground");
        }

        public void MoveUp()
        {
            Console.WriteLine("Moving Up on air");
        }

        public void MoveDown()
        {
            Console.WriteLine("Moving Down on air");
        }
    }
}
