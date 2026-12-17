using System;
using System.Collections.Generic;
using System.Text;

namespace MS.Exer5Smet.UI
{
    internal class CMilesPerGallon
    {
        //constructors
        public double Miles { get; set; }
        public double Gallons { get; set; }

        public CMilesPerGallon(double miles, double gallons)
        {
            Miles = miles;
            Gallons = gallons;
        }

        public string MPGCalc(double miles, double gallons)
        {
            //calculate miles per gallon and return it as a string with 2 decimal places
            double output = miles / gallons;
            return output.ToString("n2");
        }
    }
}
