using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulanık_Mantık
{
    public class FuzzyRule
    {
        public Dictionary<string, string> Antecedents { get; set; } 
        public Dictionary<string, string> Consequents { get; set; } 

        public FuzzyRule()
        {
            Antecedents = new Dictionary<string, string>();
            Consequents = new Dictionary<string, string>();
        }
    }
}
