using System;
using System.Collections.Generic;
using System.Text;

namespace SEOreMapGenerator.Models
{
    internal class GeneratorConfig
    {
        public double PlanetDiameterKm { get; set; }
        public int OutputImageWidthPx { get; set; }
        public List<OreMapping>? OreMappings { get; set; }
    }
}
