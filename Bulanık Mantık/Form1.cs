using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bulanık_Mantık
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private FuzzyInferenceSystem fuzzySystem;

        private void Form1_Load(object sender, EventArgs e)
        {
            fuzzySystem = new FuzzyInferenceSystem();

            // Hassaslık
            var hassaslik = new InputVariable("Hassaslik");
            hassaslik.MembershipFunctions.Add(new MembershipFunction("Saglam", -4, -1.5, 2, 4));
            hassaslik.MembershipFunctions.Add(new MembershipFunction("Orta", 3, 5, 7));
            hassaslik.MembershipFunctions.Add(new MembershipFunction("Hassas", 5.5, 8, 12.5, 14));
            fuzzySystem.Inputs.Add(hassaslik);

            // Miktar
            var miktar = new InputVariable("Miktar");
            miktar.MembershipFunctions.Add(new MembershipFunction("Kucuk", -4, -1.5, 2, 4));
            miktar.MembershipFunctions.Add(new MembershipFunction("Orta", 3, 5, 7));
            miktar.MembershipFunctions.Add(new MembershipFunction("Buyuk", 5.5, 8, 12.5, 14));
            fuzzySystem.Inputs.Add(miktar);

            // Kirlilik
            var kirlilik = new InputVariable("Kirlilik");
            kirlilik.MembershipFunctions.Add(new MembershipFunction("Kucuk", -4.5, -2.5, 2, 4.5));
            kirlilik.MembershipFunctions.Add(new MembershipFunction("Orta", 3, 5, 7));
            kirlilik.MembershipFunctions.Add(new MembershipFunction("Buyuk", 5.5, 8, 12.5, 15));
            fuzzySystem.Inputs.Add(kirlilik);

            // Çıkışlar (Dönüş Hızı)
            var donusHizi = new OutputVariable("DonusHizi");
            donusHizi.MembershipFunctions.Add(new MembershipFunction("Hassas", -5.8, -2.8, 0.5, 1.5));
            donusHizi.MembershipFunctions.Add(new MembershipFunction("NormalHassas", 0.5, 2.75, 5));
            donusHizi.MembershipFunctions.Add(new MembershipFunction("Orta", 2.75, 5, 7.25));
            donusHizi.MembershipFunctions.Add(new MembershipFunction("NormalGuclu", 5, 7.25, 9.5));
            donusHizi.MembershipFunctions.Add(new MembershipFunction("Guclu", 8.5, 9.5, 12.8, 15.2));
            fuzzySystem.Outputs.Add(donusHizi);

            // Çıkışlar (Süre)
            var sure = new OutputVariable("Sure");
            sure.MembershipFunctions.Add(new MembershipFunction("Kisa", -46.5, -25.28, 22.3, 39.9));
            sure.MembershipFunctions.Add(new MembershipFunction("NormalKisa", 22.3, 39.9, 57.5));
            sure.MembershipFunctions.Add(new MembershipFunction("Orta", 39.9, 57.5, 75.1));
            sure.MembershipFunctions.Add(new MembershipFunction("NormalUzun", 57.5, 75.1, 92.7));
            sure.MembershipFunctions.Add(new MembershipFunction("Uzun", 75, 92.7, 111.6, 130));
            fuzzySystem.Outputs.Add(sure);

            // Çıkışlar (Deterjan Miktarı)
            var deterjan = new OutputVariable("Deterjan");
            deterjan.MembershipFunctions.Add(new MembershipFunction("CokAz", 0, 0, 20, 85));
            deterjan.MembershipFunctions.Add(new MembershipFunction("Az", 20, 85, 150));
            deterjan.MembershipFunctions.Add(new MembershipFunction("Orta", 85, 150, 215));
            deterjan.MembershipFunctions.Add(new MembershipFunction("Fazla", 150, 215, 280));
            deterjan.MembershipFunctions.Add(new MembershipFunction("CokFazla", 215, 280, 300, 300));
            fuzzySystem.Outputs.Add(deterjan);

            AddRules();
        }
        private void AddRules()
        {
            fuzzySystem.Rules.Add(new FuzzyRule
            {
                Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Kucuk" } },
                Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Kisa" }, { "Deterjan", "CokAz" } }
            });

            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Kisa" }, { "Deterjan", "CokAz" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "Kisa" }, { "Deterjan", "Az" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "NormalKisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Orta" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Kisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Orta" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "NormalKisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Orta" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "Orta" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "NormalKisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "Orta" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Hassas" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "NormalUzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "NormalKisa" }, { "Deterjan", "Az" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "Kisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "NormalGuclu" }, { "Sure", "Orta" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Orta" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "NormalHassas" }, { "Sure", "NormalKisa" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Orta" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "Orta" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Orta" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Uzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Orta" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "NormalUzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Orta" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Hassas" }, { "Sure", "Uzun" }, { "Deterjan", "CokFazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "Orta" }, { "Deterjan", "Az" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalGuclu" }, { "Sure", "Orta" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Kucuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Guclu" }, { "Sure", "NormalUzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Orta" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "Orta" }, { "Sure", "Orta" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Orta" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalGuclu" }, { "Sure", "NormalUzun" }, { "Deterjan", "Orta" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Orta" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Guclu" }, { "Sure", "Orta" }, { "Deterjan", "CokFazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Kucuk" } }, Consequents = { { "DonusHizi", "NormalGuclu" }, { "Sure", "NormalUzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Orta" } }, Consequents = { { "DonusHizi", "NormalGuclu" }, { "Sure", "Uzun" }, { "Deterjan", "Fazla" } } });
            fuzzySystem.Rules.Add(new FuzzyRule { Antecedents = { { "Hassaslik", "Saglam" }, { "Miktar", "Buyuk" }, { "Kirlilik", "Buyuk" } }, Consequents = { { "DonusHizi", "Guclu" }, { "Sure", "Uzun" }, { "Deterjan", "CokFazla" } } });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double hassaslik = (double)numericUpDownHassaslik.Value;
            double miktar = (double)numericUpDownMiktar.Value;
            double kirlilik = (double)numericUpDownKirlilik.Value;


            var inputValues = new Dictionary<string, double>
    {
        { "Hassaslik", hassaslik },
        { "Miktar", miktar },
        { "Kirlilik", kirlilik }
    };

            var triggeredRules = new List<(FuzzyRule rule, double strength)>();

            foreach (var rule in fuzzySystem.Rules)
            {
                double minStrength = double.MaxValue;

                foreach (var antecedent in rule.Antecedents)
                {
                    var input = fuzzySystem.Inputs.FirstOrDefault(i => i.Name == antecedent.Key);
                    if (input != null)
                    {
                        var fuzzified = input.Fuzzify(inputValues[antecedent.Key]);
                        double membership = fuzzified.ContainsKey(antecedent.Value) ? fuzzified[antecedent.Value] : 0;
                        minStrength = Math.Min(minStrength, membership);
                    }
                }

                if (minStrength > 0)
                {
                    triggeredRules.Add((rule, minStrength));
                }
            }
            listBoxKurallar.Items.Clear();
            foreach (var (rule, strength) in triggeredRules)
            {
                string donusHizi = rule.Consequents.ContainsKey("DonusHizi") ? rule.Consequents["DonusHizi"] : "-";
                string sure = rule.Consequents.ContainsKey("Sure") ? rule.Consequents["Sure"] : "-";
                string deterjan = rule.Consequents.ContainsKey("Deterjan") ? rule.Consequents["Deterjan"] : "-";

                string ruleText =
                    $"{string.Join(" | ", rule.Antecedents.Select(a => $"{a.Key}: {a.Value}"))}\n" +
                    $" Dönüş Hızı: {donusHizi}\n" +
                    $" Süre: {sure}\n" +
                    $" Deterjan: {deterjan}\n" +
                    $" (Güç: {strength:F2})";

                listBoxKurallar.Items.Add(ruleText);
            }

            var outputs = new Dictionary<string, double>();

            double donusHiziCentroid = fuzzySystem.CalculateCentroid("DonusHizi", triggeredRules);
            double sureCentroid = fuzzySystem.CalculateCentroid("Sure", triggeredRules);
            double deterjanCentroid = fuzzySystem.CalculateCentroid("Deterjan", triggeredRules);

            lblDonusHiziCentroid.Text = $"Dönüş Hızı (Centroid): {donusHiziCentroid:F2}";
            lblSureCentroid.Text = $"Süre (Centroid): {sureCentroid:F2}";
            lblDeterjanCentroid.Text = $"Deterjan (Centroid): {deterjanCentroid:F2}";

            foreach (var output in fuzzySystem.Outputs)
            {
                double numerator = 0;
                double denominator = 0;

                foreach (var (rule, strength) in triggeredRules)
                {
                    if (rule.Consequents.ContainsKey(output.Name))
                    {
                        var outputMfName = rule.Consequents[output.Name];
                        var mf = output.MembershipFunctions.FirstOrDefault(m => m.Name == outputMfName);
                        if (mf != null)
                        {
                            double center = mf.Points.Length == 3 ? mf.Points[1] : (mf.Points[1] + mf.Points[2]) / 2.0;
                            numerator += center * strength;
                            denominator += strength;
                        }
                    }
                }
                outputs[output.Name] = (denominator == 0) ? 0 : numerator / denominator;
            }
            lblDonusHiziSonuc.Text = $"Dönüş Hızı: {outputs["DonusHizi"]:F2}";
            lblSureSonuc.Text = $"Süre: {outputs["Sure"]:F2}";
            lblDeterjanSonuc.Text = $"Deterjan Miktarı: {outputs["Deterjan"]:F2}";
        }

    }
}
