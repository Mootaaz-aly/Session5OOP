using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question1
{
    internal class Rectangle : IRectangle
    {
        #region Properties
        public double length { get; set; }
        public double width { get; set; }
        public double Area
        {
            get { return length * width; }
        }

        #endregion

        #region Constructor

        public Rectangle(int l, int w)
        {
            length = l;    
            width = w;
        }

        #endregion

        #region Methods
        public void DisplayShapeInfo()
        {
            Console.WriteLine("It's Rectangle");
            Console.WriteLine($"Area : {Area}, Lenght: {length}, Width: {width}");
        }

        #endregion


    }
}
