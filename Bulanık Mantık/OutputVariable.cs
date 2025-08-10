using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulanık_Mantık
{
    public class OutputVariable
    {
        public string Name { get; set; }
        public List<MembershipFunction> MembershipFunctions { get; set; }

        public OutputVariable(string name)
        {
            Name = name;
            MembershipFunctions = new List<MembershipFunction>();
        }
    }
}
