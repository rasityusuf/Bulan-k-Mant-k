using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulanık_Mantık
{
    public class InputVariable
    {
        public string Name { get; set; }
        public List<MembershipFunction> MembershipFunctions { get; set; }

        public InputVariable(string name)
        {
            Name = name;
            MembershipFunctions = new List<MembershipFunction>();
        }

        public Dictionary<string, double> Fuzzify(double value)
        {
            var results = new Dictionary<string, double>();
            foreach (var mf in MembershipFunctions)
            {
                results[mf.Name] = mf.CalculateMembership(value);
            }
            return results;
        }
    }
}
