using System;
using System.Collections.Generic;
using System.Text;

namespace SEOreMapGenerator.Models
{
    internal class OreMapping
    {
        public string Name { get; set; } = "";
        public byte BlueChannelValue { get; set; }
        public double MinVeinDiameterKm { get; set; }
        public double MaxVeinDiameterKm { get; set; }
        public double MinDistanceToNextVeinKm { get; set; }
        public double MaxDistanceToNextVeinKm { get; set; }
    }
}
