using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulanık_Mantık
{
    public class MembershipFunction
    {
        public string Name { get; set; }
        public double[] Points { get; set; } 

        public MembershipFunction(string name, params double[] points)
        {
            Name = name;
            Points = points;
        }

        public double CalculateMembership(double x)
        {
            if (Points.Length == 3) 
            {
                double a = Points[0], b = Points[1], c = Points[2];
                if (x <= a || x >= c) return 0;
                else if (x == b) return 1;
                else if (x > a && x < b) return (x - a) / (b - a);
                else return (c - x) / (c - b);
            }
            else if (Points.Length == 4) 
            {
                double a = Points[0], b = Points[1], c = Points[2], d = Points[3];
                if (x <= a || x >= d) return 0;
                else if (x >= b && x <= c) return 1;
                else if (x > a && x < b) return (x - a) / (b - a);
                else return (d - x) / (d - c);
            }
            else
            {
                throw new Exception("Üyelik fonksiyonu yanlış tanımlanmış.");
            }
        }
    }
}
