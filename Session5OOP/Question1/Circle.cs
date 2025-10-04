using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question1
{
    internal class Circle : ICircle
    {
        #region Properties

        public double radius { get; set; }

        public double Area
        {
            get
            {
                return (3.14 * radius * radius);
            }
        }

        #endregion

        #region Constructor

        public Circle(double r)
        {
            radius = r;
        }


        #endregion

        #region Methods

        public void DisplayShapeInfo()
        {
            Console.WriteLine("It's Circle");
            Console.WriteLine($"Area : {Area}, Radius: {radius}");
        }

        #endregion

    }
}
