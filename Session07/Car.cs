using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session07
{
    internal class Car : IMoveable
    {
        //public int Id { get; set; }
        //public string Model { get; set; }
        //public double Speed { get; set; }
        //public virtual void MoveForward()
        //{
        //    Console.WriteLine("Moving Forward on Ground");
        //}

        //public virtual void MoveBackward()
        //{
        //    Console.WriteLine("Moving Backward on Ground");
        //}
        public void MoveBackward()
        {
            Console.WriteLine("Moving Backward on Ground");
        }

        public void MoveForward()
        {
            Console.WriteLine("Moving Forward on Ground");
        }
    }
}
