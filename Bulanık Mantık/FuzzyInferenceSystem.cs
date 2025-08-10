using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulanık_Mantık
{
    public class FuzzyInferenceSystem
    {
        public List<InputVariable> Inputs { get; set; }
        public List<OutputVariable> Outputs { get; set; }
        public List<FuzzyRule> Rules { get; set; }

        public FuzzyInferenceSystem()
        {
            Inputs = new List<InputVariable>();
            Outputs = new List<OutputVariable>();
            Rules = new List<FuzzyRule>();
        }
        public double CalculateCentroid(string outputName, List<(FuzzyRule rule, double strength)> triggeredRules)
        {
            var output = Outputs.FirstOrDefault(o => o.Name == outputName);
            if (output == null) return 0;

            double stepSize = 0.1;
            double start = output.MembershipFunctions.Min(mf => mf.Points.Min());
            double end = output.MembershipFunctions.Max(mf => mf.Points.Max());

            double numerator = 0;
            double denominator = 0;

            for (double z = start; z <= end; z += stepSize)
            {
                double membership = 0;

                foreach (var (rule, strength) in triggeredRules)
                {
                    if (rule.Consequents.ContainsKey(output.Name))
                    {
                        var mfName = rule.Consequents[output.Name];
                        var mf = output.MembershipFunctions.FirstOrDefault(m => m.Name == mfName);
                        if (mf != null)
                        {
                            double mfValue = mf.CalculateMembership(z);
                            membership = Math.Max(membership, Math.Min(strength, mfValue));
                        }
                    }
                }

                numerator += z * membership;
                denominator += membership;
            }

            return (denominator == 0) ? 0 : numerator / denominator;
        }

    }

}
