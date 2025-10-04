using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5OOP.Question1
{
    internal interface IRectangle : IShape
    {
        public double length { get; set; }
        public double width { get; set; }

    }
}
