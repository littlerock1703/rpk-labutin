using System;
using System.Collections.Generic;

namespace ExtrusionResearch
{
    public static class MathModel
    {
        private const double R = 8.314;

        public static double CalculateDegradationIndex(double Q, double T, double Ve,
            double TauD, double Td, double Ed)
        {
            double T_kelvin = T + 273.15;
            double Td_kelvin = Td + 273.15;

            double exponent = (Ed / R) * (1.0 / Td_kelvin - 1.0 / T_kelvin);
            double Id = (Ve / (Q * TauD)) * Math.Exp(exponent) * 100.0;

            return Id;
        }
    }

    public class ResearchData
    {
        public Material Material { get; set; }
        public double Ve { get; set; }
        public double Qmin { get; set; }
        public double Qmax { get; set; }
        public double DeltaQ { get; set; }
        public double Tmin { get; set; }
        public double Tmax { get; set; }
        public double DeltaT { get; set; }
        public double Td { get; set; }
        public double Ed { get; set; }
        public double TauD { get; set; }
    }

    public class CalculationResult
    {
        public double FlowRate { get; set; }
        public double Temperature { get; set; }
        public double DegradationIndex { get; set; }
    }

    public class Material
    {
        public string Name { get; set; }
        public double DefaultTd { get; set; }
        public double DefaultEd { get; set; }
        public double DefaultTauD { get; set; }

        public Material(string name, double td, double ed, double tauD)
        {
            Name = name;
            DefaultTd = td;
            DefaultEd = ed;
            DefaultTauD = tauD;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public static class MaterialManager
    {
        public static List<Material> Materials { get; } = new List<Material>
        {
            new Material("Поливинилхлорид (ПВХ)", 190, 79000, 10),
            new Material("Полиэтилен низкого давления (ПНД)", 220, 85000, 15),
            new Material("Полипропилен (ПП)", 200, 82000, 12)
        };

        public static void AddMaterial(string name, double td, double ed, double tauD)
        {
            Materials.Add(new Material(name, td, ed, tauD));
        }

        public static void RemoveMaterial(Material material)
        {
            Materials.Remove(material);
        }
    }
}